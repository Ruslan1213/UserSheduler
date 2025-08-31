using Common.Mediator.Interfaces;
using Moq;
using UserSheduler.Application.Handlers.Commands;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Domain.Enums;

namespace UserSheduler.Application.Tests.Handlers.Commands;

public class AssignWorkToUserCommandHandlerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly AssignWorkToUserCommandHandler _handler;

    public AssignWorkToUserCommandHandlerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _handler = new AssignWorkToUserCommandHandler(_mediatorMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WhenUserAvailable_ReturnsInProgressStatus()
    {
        // Arrange
        int[] previosIterations = [6];
        var expected = new UserWorkHistoryDto(2, 9, 4);
        var command = new AssignWorkToUserCommand(
            WorkId: 9,
            MaxWorksCountUserCount: 3,
            IterationId: 4,
            PreviosIterationIds: previosIterations);

        var availableUserResult = new GetAvailableUserQueryResult(2);

        _mediatorMock
            .Setup(m => m.SendQueryAsync<GetAvailableUserQuery, GetAvailableUserQueryResult>(
                It.IsAny<GetAvailableUserQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(availableUserResult);

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.Equal(WorkStatus.InProgress, result.Status);
        Assert.NotNull(result.UserWorkHistoryDto);
        Assert.Equal(result.UserWorkHistoryDto, expected);

        _mediatorMock.Verify(
            m => m.SendQueryAsync<GetAvailableUserQuery, GetAvailableUserQueryResult>(
                It.Is<GetAvailableUserQuery>(q => q.WorkId == 9 &&
                        q.WorksCount == 3 &&
                        q.CurrentIterationId == 4 &&
                        Enumerable.SequenceEqual(q.PreviosIterations, previosIterations)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenUserNotAvailable_ReturnsWaitingStatus()
    {
        // Arrange
        int[] previosIterations = [1, 3, 5, 2, 6, 67];
        var command = new AssignWorkToUserCommand(
            WorkId: 10,
            MaxWorksCountUserCount: 3,
            IterationId: 2,
            PreviosIterationIds: previosIterations);

        var availableUserResult = new GetAvailableUserQueryResult(null);

        _mediatorMock
            .Setup(m => m.SendQueryAsync<GetAvailableUserQuery, GetAvailableUserQueryResult>(
                It.IsAny<GetAvailableUserQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(availableUserResult);

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.Equal(WorkStatus.Waiting, result.Status);
        Assert.Null(result.UserWorkHistoryDto);

        _mediatorMock.Verify(
            m => m.SendQueryAsync<GetAvailableUserQuery, GetAvailableUserQueryResult>(
                It.Is<GetAvailableUserQuery>(q => q.WorkId == 10 &&
                        q.WorksCount == 3 &&
                        q.CurrentIterationId == 2 &&
                        Enumerable.SequenceEqual(q.PreviosIterations, previosIterations)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
