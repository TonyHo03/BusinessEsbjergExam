using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class LedgerTests
{
    private static readonly Guid EmployeeId = Guid.NewGuid();

    private const decimal FullTimeDay = 7.4m; // 37 t / 5

    private static LedgerEntry Entry(HolidayAccount account, int year, decimal days) => new()
    {
        Id = Guid.NewGuid(),
        EmployeeId = EmployeeId,
        Account = account,
        EarningYear = year,
        Type = LedgerEntryType.Usage,
        Days = days,
        Hours = days * FullTimeDay,
        EntryDate = new DateOnly(2026, 7, 6)
    };

    private static IReadOnlyList<LedgerEntry> Allocate(HolidayAccount account, decimal hours, DateOnly date,
        PeriodBalance[] balances, decimal debtLimitDays = 0m, decimal dayLength = FullTimeDay) =>
        Ledger.AllocateUsage(EmployeeId, account, hours, dayLength, date, balances, debtLimitDays: debtLimitDays);

    [Fact]
    public void The_two_accounts_are_never_mixed()
    {
        // Arrange: masser af uge 1–5, men kun 1 dag tilbage på 6. ferieuge
        var balances = new[]
        {
            new PeriodBalance(HolidayAccount.Weeks1To5, 2025, 25m, 0m),
            new PeriodBalance(HolidayAccount.Week6, 2025, 5m, -4m) // kun 1 dag på 6. ferieuge
        };

        // Act
        Action useTwoDays = () => Allocate(HolidayAccount.Week6, 14.8m, new DateOnly(2026, 11, 16), balances);

        // Assert: der lånes ikke fra uge 1–5
        Assert.Throws<InvalidOperationException>(useTwoDays);
    }

}