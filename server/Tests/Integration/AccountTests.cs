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
    public async Task A_password_shorter_than_12_characters_is_rejected()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/User", new
        {
            name = "Short", email = NewEmail(), password = "short123", role = "Employee", startDate = "2025-09-01"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_both_give_401()
    {
        var email = NewEmail();
        await CreateEmployee(email);

        Assert.Equal(HttpStatusCode.Unauthorized, await Login(email, "WrongPassword1"));
        Assert.Equal(HttpStatusCode.Unauthorized, await Login(NewEmail(), Password));
        Assert.Equal(HttpStatusCode.OK, await Login(email, Password));
    }

    [Fact]
    public async Task An_inactive_employee_cannot_log_in()
    {
        var email = NewEmail();
        var id = await CreateEmployee(email);

        await factory.CreateClient().PostAsync($"/api/User/deactivate/{id}", null);

        Assert.Equal(HttpStatusCode.Forbidden, await Login(email, Password));
    }

    [Fact]
    public async Task An_employee_can_change_their_own_password()
    {
        var email = NewEmail();
        var me = As(await CreateEmployee(email));

        var wrongCurrent = await me.PutAsJsonAsync("/api/User/me/password",
            new { currentPassword = "NotMyPassword1", newPassword = "NewPassword123" });
        Assert.Equal(HttpStatusCode.BadRequest, wrongCurrent.StatusCode);

        var tooShort = await me.PutAsJsonAsync("/api/User/me/password",
            new { currentPassword = Password, newPassword = "short" });
        Assert.Equal(HttpStatusCode.BadRequest, tooShort.StatusCode);

        var ok = await me.PutAsJsonAsync("/api/User/me/password",
            new { currentPassword = Password, newPassword = "NewPassword123" });
        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, await Login(email, Password));
        Assert.Equal(HttpStatusCode.OK, await Login(email, "NewPassword123"));
    }

    [Fact]
    public async Task Only_admin_can_reset_a_password()
    {
        var email = NewEmail();
        var id = await CreateEmployee(email);

        var byEmployee = await As(id).PutAsync($"/api/User/reset/{id}", null);
        Assert.Equal(HttpStatusCode.Forbidden, byEmployee.StatusCode);

        var byAdmin = await factory.CreateClient().PutAsync($"/api/User/reset/{id}", null);
        Assert.Equal(HttpStatusCode.OK, byAdmin.StatusCode);
        var temporary = (await byAdmin.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("temporaryPassword").GetString()!;

        Assert.Equal(HttpStatusCode.OK, await Login(email, temporary));
        Assert.Equal(HttpStatusCode.Unauthorized, await Login(email, Password));
    }
}