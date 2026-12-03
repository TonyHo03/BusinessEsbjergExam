using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class HolidayPeriodsTests
{
    [Fact]
    public void Weeks1To5_can_be_used_from_earning_start_until_31_december_the_following_year()
    {
        // Arrange
        const int earnedFrom = 2025;

        // Act
        var start = HolidayPeriods.UsageStart(HolidayAccount.Weeks1To5, earnedFrom);
        var end = HolidayPeriods.UsageEnd(HolidayAccount.Weeks1To5, earnedFrom);

        // Assert: samtidighedsferie, kan bruges mens den optjenes
        Assert.Equal(new DateOnly(2025, 9, 1), start);
        Assert.Equal(new DateOnly(2026, 12, 31), end);
    }

    [Fact]
    public void Week6_earned_in_2026_can_be_used_from_1_may_2027_to_30_april_2028()
    {
        // Arrange: eksemplet fra casen
        const int earnedIn = 2026;

        // Act
        var start = HolidayPeriods.UsageStart(HolidayAccount.Week6, earnedIn);
        var end = HolidayPeriods.UsageEnd(HolidayAccount.Week6, earnedIn);

        // Assert
        Assert.Equal(new DateOnly(2027, 5, 1), start);
        Assert.Equal(new DateOnly(2028, 4, 30), end);
    }

}