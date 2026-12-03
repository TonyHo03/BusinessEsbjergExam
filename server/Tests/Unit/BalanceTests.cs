using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class BalancesTests
{
    private static readonly DateOnly Today = new(2026, 11, 10);

    private static readonly Employee Mette = new()
    {
        Id = Guid.NewGuid(),
        StartDate = new DateOnly(2025,
            9,
            1),
        Role = Roles.Employee
    };

    // Saldi føres i dage. For en fuldtidsansat er en feriedag 7,4 t (37 / 5),
    // så testene omregner til timer for at kunne sammenligne med tallene fra skitsen
    private const decimal FullTimeDay = 7.4m;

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

    private static IReadOnlyList<PeriodBalance> MetteBalances() =>
        Balances.For(Mette, Parameters, SummerHoliday, Today);

    private static PeriodBalance Find(IEnumerable<PeriodBalance> balances, HolidayAccount account, int year) =>
        balances.Single(b => b.Account == account && b.EarningYear == year);

    [Fact]
    public void Previous_weeks1to5_period_expires_31_december_and_needs_action()
    {
        // Arrange & Act: Mettes periode optjent 2025–26
        var b = Find(MetteBalances(), HolidayAccount.Weeks1To5, 2025);

        // Assert
        Assert.Equal(9.96m, Math.Round(b.Remaining, 2));                // 24,96 − 15 dage
        Assert.Equal(73.70m, Math.Round(b.Remaining * FullTimeDay, 2)); // 184,70 − 111 t
        Assert.Equal(new DateOnly(2026, 12, 31), b.ExpiresOn);
        Assert.Equal(ExpiryStatus.ExpiringSoon, b.StatusOn(Today));
        Assert.True(b.NeedsAction(Today));
    }

}