using System.Security.Claims;
using Infra;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.DTOs;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(EmployeeService employeeService, JwtTokenService jwt, IConfiguration config) : ControllerBase
{
    const string CookieName = "access_token";
    readonly bool _cookieSecure = config.GetValue("Jwt:CookieSecure", true);

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrEmpty(req.Password))
            return BadRequest(new { error = "Username and password are required" });

        var user = await employeeService.Login(req.Email, req.Password);
        if (user is null) return Unauthorized();
        if (user.Status == Status.Inactive) return Forbid();

        var (token, expires) = jwt.Create(user);
        HttpContext.Response.Cookies.Append(CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = _cookieSecure,
            SameSite = SameSiteMode.Strict,
            Expires = expires,
            Path = "/"
        });
        return Ok(user);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Response.Cookies.Delete(CookieName, new CookieOptions
        {
            HttpOnly = true, Secure = _cookieSecure, SameSite = SameSiteMode.Strict, Path = "/"
        });
        
        return NoContent();
    }
    
    [HttpGet("me"), Authorize]
    public ActionResult<CurrentLoggedUser> Me()
    {

        var id = User.FindFirst("sub")?.Value;
        var role = User.FindFirst("role")?.Value;
        var name = User.FindFirst("name")?.Value;
        var email = User.FindFirst("email")?.Value;


        bool result = Enum.TryParse(role, out Roles newRole);

        if (!result) return BadRequest();
        
        return Ok(new CurrentLoggedUser(new() {Id = Guid.Parse(id!), Name = name!,Role = newRole, Email = email!}));
    }
}