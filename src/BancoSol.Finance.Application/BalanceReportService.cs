using BancoSol.Finance.Domain;

namespace BancoSol.Finance.Application;

public interface IBalanceReportService
{
    Task<BalanceReportResponse> GetBalanceAsync(BalanceQuery query, CancellationToken ct);
}

public sealed class BalanceReportService(IIncomeRepository repository, IExchangeRateProvider rates)
    : IBalanceReportService
{
    // CU 5 — Balance consolidado
    public async Task<BalanceReportResponse> GetBalanceAsync(BalanceQuery query, CancellationToken ct)
    {
        var target = CurrencyParser.Parse(query.Currency);
        if (query.From > query.To)
            throw new DomainValidationException("'from' debe ser menor o igual a 'to'.");

        var totals = await repository.GetTotalsByCurrencyAsync(query.From, query.To, ct);

        // Si todo está en la moneda pedida, no hace falta llamar a HexaRate
        var rate = totals.Any(t => t.Currency != target) ? await rates.GetUsdToBobAsync(ct) : null;

        var total = BalanceCalculator.Calculate(
            totals.Select(t => new MoneyAmount(t.Total, t.Currency)), target, rate?.Rate ?? 1m);

        return new BalanceReportResponse
        {
            From = query.From,
            To = query.To,
            Currency = target.ToString(),
            Total = total,
            ExchangeRate = rate is null ? null : ExchangeRateResponse.From(rate)
        };
    }
}
