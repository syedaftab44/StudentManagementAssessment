using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService
    ) : ControllerBase
{

    [HttpPost("login")]
    public async Task<IActionResult> Login( [FromBody] LoginRequestDto loginRequest)
    {
        return Ok(await authService.LoginAsync(loginRequest));
    }
}
