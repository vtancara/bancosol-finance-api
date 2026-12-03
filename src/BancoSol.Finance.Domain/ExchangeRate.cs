namespace BancoSol.Finance.Domain;

/// <summary>Cuántas unidades de <c>Target</c> vale 1 unidad de <c>Base</c> (BOB por 1 USD).</summary>
public sealed record ExchangeRate(string Base, string Target, decimal Rate);
