using Domain.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace Adapters.In.Http.Controllers;

[ApiController, Route("api/v1/students")]
public sealed class StudentsController(
    IListStudentsUseCase listStudents,
    IRegisterStudentUseCase registerStudent) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var students = await listStudents.Execute();
        return Ok(new { data = students });
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterStudentCommand cmd)
    {
        await registerStudent.Execute(cmd);
        return Ok(new { data = new { message = "Student registered. Audition scheduled." } });
    }
}
