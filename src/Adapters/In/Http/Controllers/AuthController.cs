using Domain.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace Adapters.In.Http.Controllers;

[ApiController, Route("api/v1/auth")]
public sealed class AuthController(IAuthenticateEmployeeUseCase authUC) : ControllerBase
{
    public sealed record LoginRequest(string Email, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var result = await authUC.Execute(req.Email, req.Password);
        return Ok(new { data = result });
    }
}
