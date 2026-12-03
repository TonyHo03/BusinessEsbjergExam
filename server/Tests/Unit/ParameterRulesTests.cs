using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class ParameterRulesTests
{
    private static readonly DateOnly Today = new(2026, 11, 19);

    private static readonly RuleParameter[] Existing =
    [
        new() { Id = Guid.NewGuid(), Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.08", EffectiveFrom = new DateOnly(2020, 9, 1) }
    ];

    private static IReadOnlyList<string> Validate(string key, string value, DateOnly from) =>
        ParameterRules.Validate(key, value, from, Today, Existing);

    [Fact]
    public void A_change_cannot_apply_to_the_past()
    {
        // Arrange
        var yesterday = Today.AddDays(-1);

        // Act
        var errors = Validate(ParameterKeys.Weeks1To5DaysPerMonth, "2.16", yesterday);

        // Assert: fortiden må ikke ændres
        Assert.Single(errors);
    }

}