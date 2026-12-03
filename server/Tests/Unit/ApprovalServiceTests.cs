using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class ApprovalServiceTests
{
    private static readonly Guid RequestId = Guid.NewGuid();
    private static readonly Guid OwnerId = Guid.NewGuid();
    private static readonly Guid AccountingUserId = Guid.NewGuid();

    // 1.–5.12.2026: 5 dage, 37 t fra uge 1–5
    private static readonly HolidayRequestSnapshot PendingRequest = new(
        RequestId, OwnerId, "Sofie Lund", RequestStatus.Pending,
        new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5), 5, 37m,
        HolidayAccount.Weeks1To5, DateTimeOffset.UtcNow, null);

    // Sofie er fuldtid og startede 1.9.2025, så hun har 24,96 dage fra 2025/26 og 6,24 fra 2026/27 den 1.12.2026
    private static readonly Employee Sofie = new()
        { Id = OwnerId, Name = "Sofie Lund", Role = Roles.Employee, StartDate = new DateOnly(2025, 9, 1) };

    private static readonly RuleParameter[] Parameters =
    [
        new() { Key = ParameterKeys.Weeks1To5DaysPerMonth, Value = "2.08", EffectiveFrom = new DateOnly(2020, 1, 1) },
        new() { Key = ParameterKeys.Week6HoursPerMonth, Value = "3.083", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ];

    private static LedgerData Data(params LedgerEntry[] entries) =>
        new(Sofie, [TestSchedules.FullTime()], entries, Parameters);

    private static ApprovalService CreateService(StubStore repository) => new(repository, TimeProvider.System);

    private static Task<DecisionResult> Decide(StubStore store, RequestAction action, string? reason = null) =>
        CreateService(store).DecideAsync(RequestId, action, reason, AccountingUserId, actorHasAccountingRights: true, default);

    [Fact]
    public async Task Cancelling_approved_holiday_gives_the_days_back()
    {
        // Arrange: godkendt ferie, der er trukket fra saldoen
        var approved = PendingRequest with { Status = RequestStatus.Approved, StartDate = new DateOnly(2099, 12, 1) };
        var usage = new LedgerEntry
        {
            Id = Guid.NewGuid(), EmployeeId = OwnerId, Account = HolidayAccount.Weeks1To5, EarningYear = 2025,
            Type = LedgerEntryType.Usage, Days = -5m, Hours = -37m, RequestId = RequestId
        };
        var store = new StubStore(approved, Data(usage));

        // Act
        var result = await Decide(store, RequestAction.Cancel);

        // Assert: modposten giver præcis de samme dage tilbage
        Assert.Equal(DecisionOutcome.Done, result.Outcome);
        var reversal = Assert.Single(store.SavedLedger);
        Assert.Equal((2025, 5m, 37m), (reversal.EarningYear, reversal.Days, reversal.Hours));
        Assert.Equal(0m, usage.Days + reversal.Days);
    }

    private sealed class StubStore(HolidayRequestSnapshot? request, LedgerData data, bool saveSucceeds = true) : IApprovalRepository
    {
        public List<ApprovalAudit> SavedAudits { get; } = [];
        public List<LedgerEntry> SavedLedger { get; } = [];

        public Task<IReadOnlyList<HolidayRequestSnapshot>> ListPendingAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<HolidayRequestSnapshot>>(request is null ? [] : [request]);

        public Task<HolidayRequestSnapshot?> GetAsync(Guid requestId, CancellationToken ct) =>
            Task.FromResult(request?.Id == requestId ? request : null);

        public Task<LedgerData> GetLedgerDataAsync(Guid employeeId, CancellationToken ct) => Task.FromResult(data);

        public Task<bool> TrySaveDecisionAsync(Guid requestId, RequestStatus expected, RequestStatus next, ApprovalAudit audit,
            IReadOnlyList<LedgerEntry> ledgerEntries, CancellationToken ct)
        {
            if (saveSucceeds)
            {
                SavedAudits.Add(audit);
                SavedLedger.AddRange(ledgerEntries);
            }
            return Task.FromResult(saveSucceeds);
        }
    }
}