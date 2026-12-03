using BancoSol.Finance.Api.Swagger;
using BancoSol.Finance.Application;
using Microsoft.AspNetCore.Mvc;

namespace BancoSol.Finance.Api.Controllers;

[ApiController]
[Route("api/exchange-rates")]
[Tags("Tipo de cambio")]
public sealed class ExchangeRatesController(IExchangeRateProvider provider) : ControllerBase
{
    /// <summary>CU 4 · Tipo de cambio vigente USD → BOB (fuente: HexaRate).</summary>
    [HttpGet("usd-bob")]
    [ProducesResponseType<ExchangeRateResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, "application/problem+json")]
    [ProblemExample(503, "Tipo de cambio no disponible", "El tipo de cambio USD/BOB no está disponible temporalmente.")]
    public async Task<IActionResult> GetUsdBob(CancellationToken ct) =>
        Ok(ExchangeRateResponse.From(await provider.GetUsdToBobAsync(ct)));
}
