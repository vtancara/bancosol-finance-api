using System.ComponentModel.DataAnnotations;
using BancoSol.Finance.Domain;

namespace BancoSol.Finance.Application;

public sealed class CreateIncomeRequest
{
    /// <summary>Monto recibido (mayor a 0, máximo 2 decimales).</summary>
    /// <example>5000</example>
    [Required(ErrorMessage = "amount es obligatorio.")]
    public decimal? Amount { get; init; }

    /// <summary>Descripción del ingreso (máximo 255 caracteres).</summary>
    /// <example>Sueldo de diciembre</example>
    [Required(ErrorMessage = "description es obligatorio.")]
    [StringLength(Income.MaxDescriptionLength, ErrorMessage = "description admite máximo 255 caracteres.")]
    public string? Description { get; init; }

    /// <summary>Fecha en que se recibió (YYYY-MM-DD).</summary>
    /// <example>2025-12-01</example>
    [Required(ErrorMessage = "receivedAt es obligatorio.")]
    public DateOnly? ReceivedAt { get; init; }

    /// <summary>Origen: sueldo, freelance, venta, etc. (máximo 50 caracteres).</summary>
    /// <example>sueldo</example>
    [Required(ErrorMessage = "source es obligatorio.")]
    [StringLength(Income.MaxSourceLength, ErrorMessage = "source admite máximo 50 caracteres.")]
    public string? Source { get; init; }

    /// <summary>Moneda: solo BOB o USD (en mayúsculas).</summary>
    /// <example>BOB</example>
    [Required(ErrorMessage = "currency es obligatorio. Valores permitidos: BOB, USD.")]
    public string? Currency { get; init; }
}

public sealed record IncomeResponse
{
    /// <example>42</example>
    public required long Id { get; init; }
    /// <example>5000</example>
    public required decimal Amount { get; init; }
    /// <example>Sueldo de diciembre</example>
    public required string Description { get; init; }
    /// <example>2025-12-01</example>
    public required DateOnly ReceivedAt { get; init; }
    /// <example>sueldo</example>
    public required string Source { get; init; }
    /// <example>BOB</example>
    public required string Currency { get; init; }
    /// <example>2025-12-01T14:03:11Z</example>
    public required DateTimeOffset CreatedAt { get; init; }

    public static IncomeResponse From(Income income) => new()
    {
        Id = income.Id,
        Amount = income.Amount,
        Description = income.Description,
        ReceivedAt = income.ReceivedAt,
        Source = income.Source,
        Currency = income.Currency.ToString(),
        CreatedAt = income.CreatedAt
    };
}

public sealed record BalanceQuery(DateOnly From, DateOnly To, string Currency);

public sealed record ExchangeRateResponse
{
    /// <example>USD</example>
    public required string Base { get; init; }
    /// <example>BOB</example>
    public required string Target { get; init; }
    /// <summary>BOB por 1 USD.</summary>
    /// <example>6.92</example>
    public required decimal Rate { get; init; }

    public static ExchangeRateResponse From(ExchangeRate rate) => new()
    {
        Base = rate.Base,
        Target = rate.Target,
        Rate = rate.Rate
    };
}

public sealed record BalanceReportResponse
{
    /// <example>2025-12-01</example>
    public required DateOnly From { get; init; }
    /// <example>2025-12-31</example>
    public required DateOnly To { get; init; }
    /// <example>BOB</example>
    public required string Currency { get; init; }
    /// <summary>Total consolidado en la moneda solicitada.</summary>
    /// <example>5692</example>
    public required decimal Total { get; init; }
    /// <summary>Tasa usada; null si no hubo nada que convertir.</summary>
    public ExchangeRateResponse? ExchangeRate { get; init; }
}
