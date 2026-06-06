using Domain.Ports.In;
using Domain.Ports.Out;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Adapters.In.Http.Controllers;

[ApiController, Route("api/v1/plays")]
public sealed class PlaysController(
    IListPlaysUseCase listPlays,
    IGetPlayDetailUseCase getPlay,
    IGetPlayFunctionsUseCase getFunctions,
    IGetPlayAttendanceUseCase getAttendance,
    IGetSettlementUseCase getSettlement,
    ICertificateGenerator certGen) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var plays = await listPlays.Execute();
        return Ok(new { data = plays });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var play = await getPlay.Execute(id);
        return Ok(new { data = play });
    }

    [HttpGet("{id}/functions")]
    public async Task<IActionResult> GetFunctions(string id)
    {
        var functions = await getFunctions.Execute(id);
        return Ok(new { data = functions });
    }

    [Authorize, HttpGet("{id}/attendance")]
    public async Task<IActionResult> GetAttendance(string id)
    {
        var attendance = await getAttendance.Execute(id);
        return Ok(new { data = attendance });
    }

    [Authorize, HttpGet("{id}/settlement")]
    public async Task<IActionResult> GetSettlement(string id)
    {
        var data = await getSettlement.Execute(id);
        return Ok(new { data });
    }

    [Authorize, HttpPost("{id}/settlement/pdf")]
    public async Task<IActionResult> GetSettlementPdf(string id)
    {
        var data = await getSettlement.Execute(id);
        var pdf  = await certGen.GenerateSettlementReport(data);
        return File(pdf, "application/pdf", $"settlement-{id}.pdf");
    }
}
