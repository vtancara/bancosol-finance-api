using BancoSol.Finance.Api.Swagger;
using BancoSol.Finance.Application;
using Microsoft.AspNetCore.Mvc;

namespace BancoSol.Finance.Api.Controllers;

[ApiController]
[Route("api/incomes")]
[Tags("Ingresos")]
public sealed class IncomesController(IIncomeService service) : ControllerBase
{
    /// <summary>CU 1 · Registra un nuevo ingreso (solo BOB o USD).</summary>
    [HttpPost]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProblemExample(400, "Solicitud inválida", "Moneda 'EUR' no soportada. Valores permitidos: BOB, USD.")]
    public async Task<IActionResult> Create([FromBody] CreateIncomeRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>CU 2 · Lista todos los ingresos (más recientes primero).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<IncomeResponse>>(StatusCodes.Status200OK, "application/json")]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(ct));

    /// <summary>CU 3 · Obtiene un ingreso por su identificador.</summary>
    /// <param name="id" example="1">Identificador único del ingreso.</param>
    /// <param name="ct">Token de cancelación.</param>
    [HttpGet("{id:long}")]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProblemExample(404, "Recurso no encontrado", "No se encontró el ingreso #999.")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));
}
