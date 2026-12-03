using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class TransferRulesTests
{
    private static readonly DateOnly Today = new(2026, 11, 18);

    // 2025-perioden udløber 31.12.2026: 25 dage optjent, 10 tilbage. 2026-perioden udløber først 31.12.2027
    private static readonly PeriodBalance[] Balances =
    [
        new(HolidayAccount.Weeks1To5, 2025, 25m, -15m),
        new(HolidayAccount.Weeks1To5, 2026, 4.16m, 0m)
    ];

    private static ParameterResolver Parameters(string enabled = "true") => new(
    [
        new RuleParameter { Key = ParameterKeys.TransferEnabled, Value = enabled, EffectiveFrom = new DateOnly(2020, 1, 1) },
        new RuleParameter { Key = ParameterKeys.TransferMaxDays, Value = "5", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ]);

    private static IReadOnlyList<string> Validate(int year, decimal days, decimal already = 0m, string enabled = "true", DateOnly? today = null) =>
        TransferRules.Validate(Balances, year, days, already, Parameters(enabled), today ?? Today);

    [Fact]
    public void More_than_five_days_is_rejected()
    {
        // Arrange
        const decimal sixDays = 6m;

        // Act
        var errors = Validate(2025, sixDays);

        // Assert: højst 5 dage (1 uge)
        Assert.Single(errors);
    }

    [Fact]
    public void Nothing_is_allowed_when_the_feature_is_turned_off()
    {
        // Arrange & Act: Business Esbjerg tillader ikke overførsel i dag
        var errors = Validate(2025, 1m, enabled: "false");

        // Assert
        Assert.Equal("Transferring holiday is turned off.", Assert.Single(errors));
    }

}