using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class AccrualTests
{
    private static readonly ParameterResolver Parameters = new(
    [
        new RuleParameter { Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.08", EffectiveFrom = new DateOnly(2020, 1, 1) },
        new RuleParameter { Key = ParameterKeys.Week6HoursPerMonth, Value = "3.083", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ]);

    private static Employee Employee(DateOnly start, DateOnly? end = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            StartDate = start,
            EndDate = end,
            Role = Roles.Employee
        };

    private static decimal Accrued(HolidayAccount account, int year, Employee employee, DateOnly asOf,
        ParameterResolver? parameters = null) =>
        Math.Round(Accrual.Accrued(account, year, employee, parameters ?? Parameters, asOf), 2);

    private static readonly Employee LongTimeEmployee = Employee(new DateOnly(2020, 1, 1));

    [Fact]
    public void Full_period_on_weeks1to5_gives_12_months()
    {
        // Arrange: hele optjeningsåret 1.9.2025–31.8.2026 er gået
        var after = new DateOnly(2026, 9, 30);

        // Act
        var accrued = Accrued(HolidayAccount.Weeks1To5, 2025, LongTimeEmployee, after);

        // Assert: 12 × 2,08 dage
        Assert.Equal(24.96m, accrued);
    }

    [Fact]
    public void Starting_mid_month_earns_for_the_days_employed()
    {
        // Arrange: start 16.9
        var employee = Employee(new DateOnly(2026, 9, 16));

        // Act
        var accrued = Accrued(HolidayAccount.Weeks1To5, 2026, employee, new DateOnly(2026, 10, 31));

        // Assert: 15/30 af september + hele oktober
        Assert.Equal(3.12m, accrued);
    }

    [Fact]
    public void A_parameter_change_only_affects_months_after_it()
    {
        // Arrange: eksemplet fra afklaringen, optjeningen ændres fra 2,08 til 2,16 dage pr. måned 1.3.2027
        var parameters = new ParameterResolver(
        [
            new RuleParameter { Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.08", EffectiveFrom = new DateOnly(2020, 1, 1) },
            new RuleParameter { Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.16", EffectiveFrom = new DateOnly(2027, 3, 1) }
        ]);

        // Act
        var accrued = Accrued(HolidayAccount.Weeks1To5, 2026, LongTimeEmployee, new DateOnly(2027, 8, 31), parameters);

        // Assert: sep–feb 6 × 2,08 + mar–aug 6 × 2,16
        Assert.Equal(25.44m, accrued);
    }
}