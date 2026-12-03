namespace BancoSol.Finance.Domain;

public enum Currency { BOB, USD }

public static class CurrencyParser
{
    /// <summary>Acepta solo "BOB" o "USD" exactos (ISO 4217, mayúsculas).</summary>
    public static bool TryParse(string? value, out Currency currency)
    {
        // No usamos Enum.TryParse porque aceptaría "0", "1" o " USD "
        currency = value == "USD" ? Currency.USD : Currency.BOB;
        return value is "BOB" or "USD";
    }

    public static Currency Parse(string? value) =>
        TryParse(value, out var currency)
            ? currency
            : throw new DomainValidationException(
                $"Moneda '{value}' no soportada. Valores permitidos: BOB, USD.");
}
