using Infra;
using Service;
using Xunit;

namespace Tests.Unit;

public class RequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 11, 10);

    private static readonly WorkSchedule[] FullTime = [TestSchedules.FullTime()];

    private static readonly ParameterResolver Parameters = new(
    [
        new RuleParameter { Key = ParameterKeys.MainHolidayDays, Value = "15", EffectiveFrom = new DateOnly(2020, 1, 1) },
        new RuleParameter { Key = ParameterKeys.NoticeMainHolidayMonths, Value = "3", EffectiveFrom = new DateOnly(2020, 1, 1) },
        new RuleParameter { Key = ParameterKeys.NoticeOtherMonths, Value = "1", EffectiveFrom = new DateOnly(2020, 1, 1) }
    ]);

    private static BalanceOutlook Outlook(decimal available = 104.49m, decimal atYearEnd = 300m, decimal debtLimit = 37m) =>
        new(available, debtLimit, new DateOnly(2027, 8, 31), atYearEnd);

    private static RequestCalculation Calc(DateOnly start, DateOnly end) =>
        RequestCalculator.Calculate(start, end, FullTime, new HashSet<DateOnly>());

    private static RequestValidation Validate(HolidayAccount account, DateOnly start, DateOnly end,
        BalanceOutlook? outlook = null, DateOnly? today = null) =>
        RequestValidator.Validate(account, Calc(start, end), outlook ?? Outlook(), Parameters, today ?? Today);

    private static bool Has(RequestValidation v, IssueCode code) => v.Issues.Any(i => i.Code == code);

    [Fact]
    public void Less_than_one_month_notice_is_rejected()
    {
        // Arrange & Act: i dag er 10.11, ferien starter 23.11
        var v = Validate(HolidayAccount.Weeks1To5, new DateOnly(2026, 11, 23), new DateOnly(2026, 11, 27));

        // Assert
        Assert.False(v.IsValid);
        Assert.True(Has(v, IssueCode.NotEnoughNotice));
    }

    [Fact]
    public void Main_holiday_needs_three_months_notice()
    {
        // Arrange & Act: 15 arbejdsdage i juni 2027, ansøgt 1.4.2027, altså under 3 måneders varsel
        var v = Validate(HolidayAccount.Weeks1To5, new DateOnly(2027, 6, 7), new DateOnly(2027, 6, 25),
            Outlook(available: 185m), today: new DateOnly(2027, 4, 1));

        // Assert
        Assert.True(v.IsMainHoliday);
        Assert.True(Has(v, IssueCode.NotEnoughNotice));
    }

    [Fact]
    public void Holiday_debt_up_to_one_week_is_allowed_with_a_warning()
    {
        // Arrange & Act: 3 uger = 111 t. Har 80 t og må låne 37 t
        var v = Validate(HolidayAccount.Weeks1To5, new DateOnly(2026, 12, 14), new DateOnly(2027, 1, 1),
            Outlook(available: 80m));

        // Assert
        Assert.True(v.IsValid);
        Assert.True(Has(v, IssueCode.UsesHolidayDebt));
        Assert.False(Has(v, IssueCode.InsufficientBalance));
    }

    [Fact]
    public void Balance_must_not_be_negative_on_31_august()
    {
        // Arrange & Act: juleferien koster 52 t, men den 31.8.2027 er der kun 40 t
        var v = Validate(HolidayAccount.Weeks1To5, new DateOnly(2026, 12, 15), new DateOnly(2026, 12, 23),
            Outlook(atYearEnd: 40m));

        // Assert
        Assert.False(v.IsValid);
        Assert.True(Has(v, IssueCode.NegativeOn31August));
    }

    [Fact]
    public void Overlapping_an_existing_request_is_rejected()
    {
        // Arrange: juleferien 15.–23.12 overlapper en ansøgning 21.–22.12
        var calc = Calc(new DateOnly(2026, 12, 15), new DateOnly(2026, 12, 23));
        HolidayPeriod[] existing = [new(new DateOnly(2026, 12, 21), new DateOnly(2026, 12, 22))];

        // Act
        var v = RequestValidator.Validate(HolidayAccount.Weeks1To5, calc, Outlook(), Parameters, Today, existing);

        // Assert
        Assert.False(v.IsValid);
        Assert.True(Has(v, IssueCode.OverlapsExistingRequest));
    }

}