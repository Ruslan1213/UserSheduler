using Common.Mediator.Interfaces;
using Microsoft.Extensions.Options;
using UserSheduler.Application.Configurations;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Interfaces;

namespace UserSheduler.Jobs;

public class WorkSheduler : BackgroundService, IDisposable
{
    private readonly ILogger<WorkSheduler> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IOptions<ShedulerConfiguration> _options;
    private readonly SemaphoreSlim _lock;
    private PeriodicTimer? time = null;

    public WorkSheduler(IServiceProvider serviceProvider, IOptions<ShedulerConfiguration> options, ILogger<WorkSheduler> logger)
    {
        _options = options;
        _serviceProvider = serviceProvider;
        _logger = logger;
        _lock = new(1, 1);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        time = new(TimeSpan.FromMinutes(_options.Value.CheckIntervalInMinutes));

        while (await time.WaitForNextTickAsync(stoppingToken))
        {
            if (!await _lock.WaitAsync(0, stoppingToken))
            {
                _logger.LogWarning("Previous scheduling iteration is still running. Skipping this tick.");
                continue;
            }

            try
            {
                using var scope = _serviceProvider.CreateScope();
                await SheduleWorks(scope.ServiceProvider.GetRequiredService<IMediator>(),
                    scope.ServiceProvider.GetRequiredService<IUnitOfWork>(),
                    scope.ServiceProvider.GetRequiredService<IOptions<ShedulerConfiguration>>(),
                    stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occurred while processing the WorkSheduler - {ex}", ex);
                throw;
            }
            finally
            {
                _lock.Release();
            }
        }
    }

    private static async Task SheduleWorks(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        IOptions<ShedulerConfiguration> options,
        CancellationToken cancellationToken)
    {
        // Get all works for sheduler
        var workIds = await mediator.SendQueryAsync<GetWorkInfoQuery, GetWorkInfoQueryResult>(
            new GetWorkInfoQuery(), cancellationToken);
        // Get previos iterations for prohibiting the use of tasks from the previous iteration
        var previosIterations = await mediator.SendQueryAsync<GetPreviosIterationIdsQuery, GetPreviosIterationIdsResult>(
            new GetPreviosIterationIdsQuery(options.Value.PreviosIterationsCount), cancellationToken);
        // Create and get current iterations
        var currentIterationResult = await mediator.SendCommandAsync<CreateIterationCommand, CreateIterationCommandResult>(
            new CreateIterationCommand(DateTime.UtcNow), cancellationToken);
        var totalUsersCount = await mediator.SendQueryAsync<GetTotalUsersQuery, int>(
            new GetTotalUsersQuery(), cancellationToken);
        var activeWorks = workIds.Works
            .Where(x => x.TotalAssignedUsersCount < totalUsersCount);
        await mediator.SendCommandAsync<CompleteWorksCommand, CompleteWorksResult>(new CompleteWorksCommand(
            workIds.Works
                .Where(x => x.TotalAssignedUsersCount >= totalUsersCount)
                .Select(x => x.Id)), cancellationToken);

        foreach (var work in activeWorks)
        {
            // Command to check whether the task should be completed, if not,
            // then search for a user for the task and return the status and the user depending on whether it was found or not
            var result = await mediator.SendCommandAsync<AssignWorkToUserCommand, AssignWorkToUserCommandResult>(
                new AssignWorkToUserCommand(
                    work.Id,
                    currentIterationResult.Id,
                    options.Value.MaxWorksForUser,
                    previosIterations.IterationIds), cancellationToken);
            // Command to check if status changed if chaged update the status
            var isStatusChanged = await mediator.SendCommandAsync<SetWorkStatusCommand, bool>(
                new SetWorkStatusCommand(work.Id, work.WorkStatus, result.Status), cancellationToken);

            // Create the assigments
            await mediator.SendCommandAsync<CreateUserWorkHistoriesCommand, UserWorkHistoryCommandResult>(
                new CreateUserWorkHistoriesCommand(
                    result.UserWorkHistoryDto),
                cancellationToken);

            if (isStatusChanged || result.UserWorkHistoryDto != null)
            {
                await unitOfWork.CommitAsync(cancellationToken);
            }
        }
    }

    public override void Dispose()
    {
        time?.Dispose();
        base.Dispose();
    }
}
