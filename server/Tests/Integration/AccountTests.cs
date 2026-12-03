using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tests.Integration;

public class AccountTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "StartPassword1";

    private static string NewEmail() => $"account{Guid.NewGuid():N}@businessesbjerg.com";

    private async Task<Guid> CreateEmployee(string email)
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/User", new
        {
            name = "Account Test", email, password = Password, role = "Employee", startDate = "2025-09-01"
        });
        Assert.True(response.StatusCode == HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<HttpStatusCode> Login(string email, string password) =>
        (await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password })).StatusCode;

    // En klient der er logget ind som medarbejderen selv
    private HttpClient As(Guid id)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Employee");
        client.DefaultRequestHeaders.Add("X-Test-User", id.ToString());
        return client;
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_both_give_401()
    {
        // Arrange
        var email = NewEmail();
        await CreateEmployee(email);

        // Act
        var wrongPassword = await Login(email, "WrongPassword1");
        var unknownEmail = await Login(NewEmail(), Password);
        var correct = await Login(email, Password);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail);
        Assert.Equal(HttpStatusCode.OK, correct);
    }

}