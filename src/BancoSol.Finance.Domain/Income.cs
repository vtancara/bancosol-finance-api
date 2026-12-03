namespace BancoSol.Finance.Domain;

public sealed class Income
{
    public const int MaxDescriptionLength = 255;
    public const int MaxSourceLength = 50;

    /// <summary>Máximo que cabe en NUMERIC(18,2).</summary>
    public const decimal MaxAmount = 9_999_999_999_999_999.99m;

    public long Id { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = default!;
    public DateOnly ReceivedAt { get; private set; }
    public string Source { get; private set; } = default!;
    public Currency Currency { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Income() { } // lo usa EF Core

    public static Income Create(decimal amount, string? description,
        DateOnly receivedAt, string? source, Currency currency)
    {
        if (amount <= 0)
            throw new DomainValidationException("El monto debe ser mayor a 0.");
        if (amount > MaxAmount)
            throw new DomainValidationException("El monto excede el máximo permitido.");
        if (decimal.Round(amount, 2) != amount)
            throw new DomainValidationException("El monto admite como máximo 2 decimales.");

        return new Income
        {
            Amount = amount,
            Description = RequireText(description, MaxDescriptionLength, "La descripción"),
            ReceivedAt = receivedAt,
            Source = RequireText(source, MaxSourceLength, "El origen").ToLowerInvariant(),
            Currency = currency,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    private static string RequireText(string? value, int maxLength, string field)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text))
            throw new DomainValidationException($"{field} es obligatorio.");
        if (text.Length > maxLength)
            throw new DomainValidationException($"{field} admite como máximo {maxLength} caracteres.");
        return text;
    }
}
