using Rastro.API.Modules.Citizens.Services;

namespace Rastro.Tests.Unit;

public sealed class CitizenReportStateMachineTests
{
    [Theory]
    [InlineData("received", "in_review", true)]
    [InlineData("received", "needs_info", true)]
    [InlineData("received", "resolved", true)]
    [InlineData("resolved", "in_review", false)]
    [InlineData("cancelled", "resolved", false)]
    [InlineData("accepted", "resolved", true)]
    [InlineData("linked", "resolved", true)]
    public void CanReviewTransitionReturnsExpectedResult(string current, string next, bool expected)
    {
        Assert.Equal(expected, CitizenReportStateMachine.CanReviewTransition(current, next));
    }

    [Theory]
    [InlineData("received", true)]
    [InlineData("needs_info", true)]
    [InlineData("in_review", false)]
    [InlineData("resolved", false)]
    public void CitizenCanCancelOnlyWhileReportIsOpen(string status, bool expected)
    {
        Assert.Equal(expected, CitizenReportStateMachine.CanCitizenCancel(status));
    }

    [Fact]
    public void LinkedDoesNotMeanResolved()
    {
        Assert.False(CitizenReportStateMachine.IsTerminal("linked"));
        Assert.True(CitizenReportStateMachine.CanReviewTransition("linked", "resolved"));
        Assert.False(CitizenReportStateMachine.CanCitizenCancel("linked"));
    }

    [Fact]
    public void LinkedAndResolvedAreTerminalOnlyForCloseStatus()
    {
        Assert.False(CitizenReportStateMachine.IsTerminal("linked"));
        Assert.True(CitizenReportStateMachine.IsTerminal("resolved"));
        Assert.True(CitizenReportStateMachine.IsTerminal("rejected"));
        Assert.True(CitizenReportStateMachine.IsTerminal("cancelled"));
    }
}
