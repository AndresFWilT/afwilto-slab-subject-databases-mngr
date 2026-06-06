using Domain.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Adapters.In.Http.Controllers;

[ApiController, Route("api/v1/certificates"), Authorize]
public sealed class CertificatesController(
    IIssueCertificatesForPlayUseCase issueForPlay,
    IIssueCertificateForStudentUseCase issueForStudent) : ControllerBase
{
    [HttpPost("play/{id}")]
    public async Task<IActionResult> IssueForPlay(string id)
    {
        await issueForPlay.Execute(id);
        return Ok(new { data = new { message = "Certificates issued" } });
    }

    public sealed record IssueSingleRequest(string PlayId, string StudentCode);

    [HttpPost("student")]
    public async Task<IActionResult> IssueForStudent([FromBody] IssueSingleRequest req)
    {
        await issueForStudent.Execute(req.PlayId, req.StudentCode);
        return Ok(new { data = new { message = "Certificate issued" } });
    }
}
