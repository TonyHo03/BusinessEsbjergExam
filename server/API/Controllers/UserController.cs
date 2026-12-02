using System.Security.Claims;
using API.Security;
using Infra;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.DTOs;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(EmployeeService service): ControllerBase
{
    
    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpGet("users")]
    public async Task<List<EmployeeDto>> GetAllUsers() => await service.GetAll();
    
    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpGet("users/{email}")]
    public async Task<EmployeeDto> GetUserByEmail(string email) => new (await service.GetByEmail(email));
    
    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpPost]
    // Returnerer den nye medarbejder, så frontend kan oprette arbejdsskemaet med det samme
    public async Task<EmployeeDto> CreateUser([FromBody] CreateEmployeeRequest request) => await service.Create(request);

    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpPut("{id}")]
    public async Task UpdateUser(Guid id, [FromBody] UpdateEmployeeRequest request) =>
        await service.Update(id, request);
    
    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpPut("reset/{id}")]
    public async Task<ResetPasswordResponse> ResetPassword(Guid id) => new(await service.Reset(id));
    
    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserRequest request)
    {
        var id = Guid.Parse(User.FindFirstValue("sub")!);
        await service.UpdateUser(id, request);
        return NoContent();
    }
    
    [Authorize]
    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var id = Guid.Parse(User.FindFirstValue("sub")!);
        await service.ChangePassword(id, request);
        return NoContent();
    }
    
    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpPost("activate/{id}")]
    public async Task ActivateUser(Guid id) => await service.SetActive(id, Status.Active);

    [Authorize(Policy = AccessPolicies.AdminRights)]
    [HttpPost("deactivate/{id}")]
    public async Task DeactivateUser(Guid id) => await service.SetActive(id, Status.Inactive);

}