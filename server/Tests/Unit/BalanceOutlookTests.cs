using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class BalanceOutlookTests
{
    private static readonly Employee Mette = new()
    {
        Id = Guid.NewGuid(),
        StartDate = new DateOnly(2025,
            9,
            1),
        Role = Roles.Employee
    };

    private static readonly WorkSchedule[] FullTime = [TestSchedules.FullTime()];

    private static readonly ParameterResolver Parameters = new(
    [
        new RuleParameter { Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.08", EffectiveFrom = new DateOnly(2020, 1, 1) },
        new RuleParameter { Key = ParameterKeys.Week6HoursPerMonth, Value = "3.083", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ]);

    // Sommerferie 2026: 111 t fra uge 1–5, optjeningsår 2025
    private static readonly LedgerEntry[] SummerHoliday =
    [
        new() { Account = HolidayAccount.Weeks1To5, EarningYear = 2025, Type = LedgerEntryType.Usage, Days = -15m, Hours = -111m }
    ];

    private static BalanceOutlook Outlook(HolidayAccount account, DateOnly start, decimal reserved = 0m,
        WorkSchedule[]? schedules = null) =>
        Balances.Outlook(Mette, schedules ?? FullTime, Parameters, SummerHoliday, account, start, reserved);

    [Fact]
    public void Waiting_a_month_gives_one_more_month_of_hours()
    {
        // Arrange & Act: saldoen ved start i november og i december
        var november = Outlook(HolidayAccount.Weeks1To5, new DateOnly(2026, 11, 23));
        var december = Outlook(HolidayAccount.Weeks1To5, new DateOnly(2026, 12, 21));

        // Assert: én måneds optjening mere (2,08 dage × 7,4 t)
        Assert.Equal(15.39m, Math.Round(december.AvailableAtStart - november.AvailableAtStart, 2));
    }

}