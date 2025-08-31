using Common.Mediator.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using UserSheduler.Application.Handlers.Commands;
using UserSheduler.Application.Handlers.Queries;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;

namespace UserSheduler.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IQueryHandler<GetUserByIdQuery, UserDto?>, GetUserByIdQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetWorkByIdQuery, WorkDto?>, GetWorkByIdQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetUserIdForCreatedWorkQuery, int?>, GetUserIdForCreatedWorkQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetWorkInfoQuery, GetWorkInfoQueryResult>, GetWorkIdsQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetPreviosIterationIdsQuery, GetPreviosIterationIdsResult>, GetPreviosIterationIdsQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetAvailableUserQuery, GetAvailableUserQueryResult>, GetAvailableUserQueryHandler>();
        serviceCollection.AddScoped<IQueryHandler<GetTotalUsersQuery, int>, GetTotalUsersQueryHandler>();
        serviceCollection.AddScoped<ICommandHandler<CreateUserCommand, CreateUserDto>, CreateUserCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<UpdateUserCommand, UserDto>, UpdateUserCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<DeleteUserCommand, bool>, DeleteUserCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<CreateWorkCommand, CreateWorkDto>, CreateWorkCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<UpdateWorkCommand, WorkDto>, UpdateWorkCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<CreateUserWorkHistoriesCommand, UserWorkHistoryCommandResult>, CreateUserWorkHistoriesCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<CreateIterationCommand, CreateIterationCommandResult>, CreateIterationCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<AssignWorkToUserCommand, AssignWorkToUserCommandResult>, AssignWorkToUserCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<SetWorkStatusCommand, bool>, SetWorkStatusCommandHandler>();
        serviceCollection.AddScoped<ICommandHandler<CompleteWorksCommand, CompleteWorksResult>, CompleteWorlksCommandHandler>();

        return serviceCollection;
    }
}
