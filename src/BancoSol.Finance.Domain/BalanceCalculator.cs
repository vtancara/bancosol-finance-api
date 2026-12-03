namespace BancoSol.Finance.Domain;

public sealed record MoneyAmount(decimal Amount, Currency Currency);

public static class BalanceCalculator
{
    // usdToBobRate = cuántos BOB vale 1 USD
    public static decimal Calculate(IEnumerable<MoneyAmount> items, Currency target, decimal usdToBobRate)
    {
        if (usdToBobRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(usdToBobRate), "El tipo de cambio debe ser mayor a 0.");

        var total = items.Sum(item => Convert(item, target, usdToBobRate));

        // Redondeamos solo al final para no acumular error
        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }

    private static decimal Convert(MoneyAmount money, Currency target, decimal rate) =>
        (money.Currency, target) switch
        {
            var (from, to) when from == to => money.Amount,
            (Currency.USD, Currency.BOB) => money.Amount * rate,
            (Currency.BOB, Currency.USD) => money.Amount / rate,
            _ => throw new NotSupportedException($"{money.Currency} → {target}")
        };
}
