using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class TeamCalendarTests
{
    // December 2026: man 7. – søn 27.
    private static readonly DateOnly From = new(2026, 12, 7);
    private static readonly DateOnly To = new(2026, 12, 27);

    private static readonly Employee Mette = Employee("Mette Jensen", new DateOnly(2025, 9, 1));
    private static readonly Employee Jonas = Employee("Jonas Nielsen", new DateOnly(2024, 1, 1));
    private static readonly Employee Sofie = Employee("Sofie Andersen", new DateOnly(2026, 12, 15));                     // starter midt i perioden
    private static readonly Employee Peter = Employee("Peter Madsen", new DateOnly(2020, 1, 1), new DateOnly(2026, 12, 10)); // stopper midt i perioden
    private static readonly Employee Lars = Employee("Lars Holm", new DateOnly(2020, 1, 1), new DateOnly(2026, 11, 30));     // stoppet før perioden

    private static readonly Employee[] Employees = [Mette, Jonas, Sofie, Peter, Lars];

    private static readonly HolidayRequest[] Requests =
    [
        Request(Mette, 14, 18, RequestStatus.Approved),
        Request(Mette, 21, 22, RequestStatus.Rejected),   // afvist: vises ikke
        Request(Jonas, 16, 23, RequestStatus.Approved),
        Request(Jonas, 7, 8, RequestStatus.Pending),      // venter: vises ikke
        Request(Peter, 3, 8, RequestStatus.Approved)      // starter før perioden
    ];

    private static readonly IReadOnlySet<DateOnly> DaysOff = new HashSet<DateOnly> { new(2026, 12, 24), new(2026, 12, 25) };

    private static TeamCalendarResponse Build() => TeamCalendar.Build(Employees, Requests, DaysOff, From, To);

    private static TeamDay Day(TeamCalendarResponse calendar, int day) =>
        calendar.Days.Single(d => d.Date == new DateOnly(2026, 12, day));

    [Fact]
    public void Counts_who_is_absent_and_present_on_a_day()
    {
        // Arrange & Act: ons 16.12, Mette og Jonas har ferie. Sofie er startet, Peter er stoppet
        var day = Day(Build(), 16);

        // Assert
        Assert.True(day.IsWorkingDay);
        Assert.Equal(2, day.Absent);
        Assert.Equal(1, day.Present);
    }

    private static Employee Employee(string name, DateOnly start, DateOnly? end = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = $"{name.Split(' ')[0].ToLower()}@businessesbjerg.com",
            StartDate = start,
            EndDate = end,
            Role = Roles.Employee
        };

    private static HolidayRequest Request(Employee employee, int startDay, int endDay, RequestStatus status) =>
        new()
        {
            Id = Guid.NewGuid(),
            EmployeeId = employee.Id,
            Account = HolidayAccount.Weeks1To5,
            StartDate = new DateOnly(2026, 12, startDay),
            EndDate = new DateOnly(2026, 12, endDay),
            Status = status
        };
}