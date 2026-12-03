using System.Net;

namespace Tests.Integration;

public class AuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string OtherEmployee = Guid.NewGuid().ToString();

    private async Task<HttpStatusCode> Get(string url, string? role = null, string? user = null, bool anonymous = false)
    {
        var client = factory.CreateClient();
        if (anonymous) client.DefaultRequestHeaders.Add("X-Test-Anonymous", "true");
        if (role is not null) client.DefaultRequestHeaders.Add("X-Test-Role", role);
        if (user is not null) client.DefaultRequestHeaders.Add("X-Test-User", user);

        return (await client.GetAsync(url)).StatusCode;
    }

    private static string Balances => $"/api/employees/{ApiFactory.MetteId}/balances";
    private static string Requests => $"/employees/{ApiFactory.MetteId}/requests";

    [Fact]
    public async Task An_employee_cannot_see_a_colleagues_balance_or_requests()
    {
        // Arrange & Act: en medarbejder spørger efter en kollegas saldo og ansøgninger
        var balances = await Get(Balances, "Employee", OtherEmployee);
        var requests = await Get(Requests, "Employee", OtherEmployee);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, balances);
        Assert.Equal(HttpStatusCode.Forbidden, requests);
    }

    [Fact]
    public async Task Only_admin_can_manage_users()
    {
        // Arrange
        const string users = "/api/User/users";

        // Act
        var asEmployee = await Get(users, "Employee");
        var asAccountant = await Get(users, "Accountant");
        var asAdmin = await Get(users, "Admin");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, asEmployee);
        Assert.Equal(HttpStatusCode.Forbidden, asAccountant);
        Assert.Equal(HttpStatusCode.OK, asAdmin);
    }

}