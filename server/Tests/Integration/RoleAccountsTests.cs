using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Service;

namespace Tests.Integration;

public class RoleAccountsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static object NewUser(string role) => new
    {
        name = $"{role} account",
        email = $"{role.ToLower()}{Guid.NewGuid():N}@businessesbjerg.com",
        password = "MyPassword123",
        role,
        startDate = "2025-09-01"
    };

    [Fact]
    public async Task There_is_only_one_accountant_account_and_it_is_not_in_the_overview()
    {
        // Arrange
        var admin = factory.CreateClient();

        // Act: opret to accountant-konti og hent medarbejderoverblikket
        var first = await admin.PostAsJsonAsync("/api/User", NewUser("Accountant"));
        var second = await admin.PostAsJsonAsync("/api/User", NewUser("Accountant"));
        var overview = await admin.GetFromJsonAsync<List<EmployeeOverviewRow>>("/api/employees/overview", ApiFactory.Json);

        // Assert: kun den første bliver oprettet, og den er ikke med i overblikket
        Assert.True(first.StatusCode == HttpStatusCode.OK, await first.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        var accountantId = (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.DoesNotContain(overview!, r => r.EmployeeId == accountantId);
    }
}