using Domain.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Adapters.In.Http.Controllers;

[ApiController, Route("api/v1/attendance"), Authorize]
public sealed class AttendanceController(
    IMarkAttendanceUseCase markAttendance,
    IMarkBulkAttendanceUseCase markBulk) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> MarkOne([FromBody] MarkAttendanceCommand cmd)
    {
        await markAttendance.Execute(cmd);
        return Ok(new { data = new { message = "Attendance marked" } });
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> MarkBulk([FromBody] BulkAttendanceCommand cmd)
    {
        await markBulk.Execute(cmd);
        return Ok(new { data = new { message = "Bulk attendance marked" } });
    }
}
