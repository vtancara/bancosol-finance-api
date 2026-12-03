using BancoSol.Finance.Domain;

namespace BancoSol.Finance.Application;

public sealed record CurrencyTotal(Currency Currency, decimal Total);

public interface IIncomeRepository
{
    Task AddAsync(Income income, CancellationToken ct);
    Task<IReadOnlyList<Income>> GetAllAsync(CancellationToken ct);
    Task<Income?> GetByIdAsync(long id, CancellationToken ct);
    Task<IReadOnlyList<CurrencyTotal>> GetTotalsByCurrencyAsync(DateOnly from, DateOnly to, CancellationToken ct);
}

public interface IExchangeRateProvider
{
    Task<ExchangeRate> GetUsdToBobAsync(CancellationToken ct);
}
