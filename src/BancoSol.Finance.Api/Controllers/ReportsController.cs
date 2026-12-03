using System.ComponentModel.DataAnnotations;
using BancoSol.Finance.Api.Swagger;
using BancoSol.Finance.Application;
using Microsoft.AspNetCore.Mvc;

namespace BancoSol.Finance.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Tags("Reportes")]
public sealed class ReportsController(IBalanceReportService service) : ControllerBase
{
    /// <summary>CU 5 · Balance consolidado en un rango de fechas (inclusivo).</summary>
    /// <param name="from" example="2025-12-01">Fecha inicial, inclusiva (YYYY-MM-DD).</param>
    /// <param name="to" example="2025-12-31">Fecha final, inclusiva (YYYY-MM-DD).</param>
    /// <param name="currency" example="BOB">Moneda del resultado: BOB o USD.</param>
    /// <param name="ct">Token de cancelación.</param>
    [HttpGet("balance")]
    [ProducesResponseType<BalanceReportResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, "application/problem+json")]
    [ProblemExample(400, "Solicitud inválida", "'from' debe ser menor o igual a 'to'.")]
    [ProblemExample(503, "Tipo de cambio no disponible", "El tipo de cambio USD/BOB no está disponible temporalmente.")]
    public async Task<IActionResult> GetBalance(
        // Nullable + Required: sin esto una fecha omitida llegaría como 0001-01-01
        [FromQuery, Required(ErrorMessage = "from es obligatorio.")] DateOnly? from,
        [FromQuery, Required(ErrorMessage = "to es obligatorio.")] DateOnly? to,
        [FromQuery, Required(ErrorMessage = "currency es obligatorio.")] string? currency,
        CancellationToken ct) =>
        Ok(await service.GetBalanceAsync(new BalanceQuery(from!.Value, to!.Value, currency!), ct));
}
