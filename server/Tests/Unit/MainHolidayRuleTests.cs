using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class MainHolidayRuleTests
{
    private static readonly WorkSchedule[] FullTime =
    [
        TestSchedules.FullTime()
    ];

    private static readonly ParameterResolver Parameters = new(
    [
        new RuleParameter { Key = ParameterKeys.MainHolidayDays, Value = "15", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ]);

    private static RequestCalculation Calc(DateOnly start, DateOnly end) =>
        RequestCalculator.Calculate(start, end, FullTime, new HashSet<DateOnly>());

    [Fact]
    public void Three_weeks_in_july_is_main_holiday()
    {
        // Arrange: 6.7–24.7.2026 = 15 arbejdsdage
        var calc = Calc(new DateOnly(2026, 7, 6), new DateOnly(2026, 7, 24));

        // Act
        var isMainHoliday = MainHolidayRule.IsMainHoliday(HolidayAccount.Weeks1To5, calc, Parameters);

        // Assert
        Assert.True(isMainHoliday);
    }

}