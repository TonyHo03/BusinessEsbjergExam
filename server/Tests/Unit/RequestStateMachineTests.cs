using Infra;
using Service.Approvals;
using Xunit;

namespace Tests.Unit;

public class RequestStateMachineTests
{
    private static readonly DateOnly Today = new(2026, 11, 10);
    private static readonly DateOnly FutureStart = Today.AddDays(30);

    private static TransitionContext Ctx(
        bool owner = false, bool accountingRights = false, DateOnly? start = null, string? reason = null) =>
        new(owner, accountingRights, start ?? FutureStart, Today, reason);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Reject_WithoutReason_IsDenied(string? reason)
    {
        // Arrange
        var ctx = Ctx(accountingRights: true, reason: reason);

        // Act
        var result = RequestStateMachine.Apply(RequestStatus.Pending, RequestAction.Reject, ctx);

        // Assert
        Assert.False(result.IsAllowed);
    }

    [Fact]
    public void RequestCancellation_ApprovedByOwnerBeforeStart_Succeeds()
    {
        // Arrange: medarbejderen selv, før ferien er startet
        var ctx = Ctx(owner: true);

        // Act
        var result = RequestStateMachine.Apply(RequestStatus.Approved, RequestAction.RequestCancellation, ctx);

        // Assert
        Assert.True(result.IsAllowed);
        Assert.Equal(RequestStatus.CancellationRequested, result.NewStatus);
    }

}