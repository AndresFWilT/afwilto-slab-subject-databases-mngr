using Domain.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Adapters.In.Http.Controllers;

[ApiController, Route("api/v1/employees"), Authorize]
public sealed class EmployeesController(IGetTeacherPlaysUseCase getTeacherPlays) : ControllerBase
{
    [HttpGet("me/plays")]
    public async Task<IActionResult> GetMyPlays()
    {
        var employeeCode = User.FindFirst("employeeCode")?.Value ?? string.Empty;
        var plays = await getTeacherPlays.Execute(employeeCode);
        return Ok(new { data = plays });
    }
}
