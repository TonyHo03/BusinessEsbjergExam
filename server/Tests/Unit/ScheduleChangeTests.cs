using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class ScheduleChangeTests
{
    private static readonly Employee Mette = new()
    {
        Id = Guid.NewGuid(),
        StartDate = new DateOnly(2025,
            9,
            1),
        Role = Roles.Employee
    };

    private static readonly ParameterResolver Parameters = new(
    [
        new RuleParameter { Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.08", EffectiveFrom = new DateOnly(2020, 1, 1) },
        new RuleParameter { Key = ParameterKeys.Week6HoursPerMonth, Value = "3.083", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ]);

    // Sommerferie 2026: 15 dage (111 t) fra uge 1–5, optjeningsår 2025
    private static readonly LedgerEntry[] SummerHoliday =
    [
        new() { Account = HolidayAccount.Weeks1To5, EarningYear = 2025, Type = LedgerEntryType.Usage, Days = -15m, Hours = -111m }
    ];

    private static readonly WorkSchedule[] AlwaysFullTime = [TestSchedules.FullTime()];

    // Fuldtid (37 t) til og med 31.12.2026, derefter deltid 6 t om dagen (30 t)
    private static readonly WorkSchedule[] PartTimeFrom2027 =
    [
        TestSchedules.Create(TestSchedules.LongAgo, "08:00-15:30", "08:00-15:30", "08:00-15:30", "08:00-15:30", "08:00-15:00",
            to: new DateOnly(2026, 12, 31)),
        TestSchedules.SameEveryDay("09:00-15:00", new DateOnly(2027, 1, 1))
    ];

    private static BalanceOutlook Outlook(WorkSchedule[] schedules, DateOnly start) =>
        Balances.Outlook(Mette, schedules, Parameters, SummerHoliday, HolidayAccount.Weeks1To5, start, 0m);

    [Fact]
    public void The_number_of_days_stays_the_same()
    {
        // Arrange: samme medarbejder, én gang på fuld tid og én gang på deltid fra 2027
        var date = new DateOnly(2027, 2, 15);

        // Act
        var fullTime = Outlook(AlwaysFullTime, date);
        var partTime = Outlook(PartTimeFrom2027, date);

        // Assert: timerne er forskellige, men antallet af dage er det samme
        Assert.Equal(
            Math.Round(fullTime.AvailableAtStart / 7.4m, 4),
            Math.Round(partTime.AvailableAtStart / 6m, 4));
    }

}