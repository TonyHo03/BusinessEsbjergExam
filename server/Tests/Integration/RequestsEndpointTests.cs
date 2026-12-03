using System.Net;
using System.Net.Http.Json;
using Infra;
using Service;

namespace Tests.Integration;

public class RequestsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    private static DateOnly MondayAfter(int days)
    {
        var date = Today.AddDays(days);
        while (date.DayOfWeek != DayOfWeek.Monday)
            date = date.AddDays(1);
        return date;
    }

    private static RequestInput Week(DateOnly monday, Guid? employeeId = null) =>
        new(employeeId ?? ApiFactory.MetteId, HolidayAccount.Weeks1To5, monday, monday.AddDays(4), "Integrationstest");

    [Fact]
    public async Task Submit_rejects_an_invalid_request_with_the_reasons()
    {
        // Arrange: en uge om 3 uger, men almindelig ferie kræver 1 måneds varsel
        var input = Week(MondayAfter(3));

        // Act
        var response = await _client.PostAsJsonAsync("/api/requests", input, ApiFactory.Json);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var preview = (await response.Content.ReadFromJsonAsync<RequestPreview>(ApiFactory.Json))!;
        Assert.Contains(preview.Issues, i => i.Code == IssueCode.NotEnoughNotice);
    }

}