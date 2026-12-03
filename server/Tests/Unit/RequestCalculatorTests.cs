using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class RequestCalculatorTests
{
    // Business Esbjergs standardskema: Man–Tor 08:00–15:30 (7,5 t), Fre 08:00–15:00 (7 t)
    private static readonly WorkSchedule FullTime = TestSchedules.FullTime();

    private static readonly IReadOnlySet<DateOnly> NoDaysOff = new HashSet<DateOnly>();

    private static RequestCalculation Calc(DateOnly start, DateOnly end,
        IReadOnlySet<DateOnly>? daysOff = null, params WorkSchedule[] schedules) =>
        RequestCalculator.Calculate(start, end,
            schedules.Length > 0 ? schedules : [FullTime],
            daysOff ?? NoDaysOff);

    [Fact]
    public void A_full_week_costs_37_hours()
    {
        // Arrange & Act: mandag–fredag med fuldtidsskema
        var result = Calc(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 20));

        // Assert: 4 × 7,5 t + 7 t
        Assert.Equal(37m, result.TotalHours);
        Assert.Equal(5, result.WorkingDays);
    }

    [Fact]
    public void A_company_day_off_costs_nothing()
    {
        // Arrange
        var christmasEve = new DateOnly(2026, 12, 24);

        // Act
        var result = Calc(christmasEve, christmasEve, new HashSet<DateOnly> { christmasEve });

        // Assert
        Assert.Equal(0m, result.TotalHours);
        Assert.Equal(DayKind.DayOff, result.Days.Single().Kind);
    }

}