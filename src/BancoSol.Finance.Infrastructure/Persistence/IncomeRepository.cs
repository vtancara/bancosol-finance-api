using BancoSol.Finance.Application;
using BancoSol.Finance.Domain;
using Microsoft.EntityFrameworkCore;

namespace BancoSol.Finance.Infrastructure.Persistence;

public sealed class IncomeRepository(AppDbContext db) : IIncomeRepository
{
    public async Task AddAsync(Income income, CancellationToken ct)
    {
        db.Incomes.Add(income);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Income>> GetAllAsync(CancellationToken ct) =>
        await db.Incomes.AsNoTracking()
            .OrderByDescending(i => i.ReceivedAt).ThenByDescending(i => i.Id)
            .ToListAsync(ct);

    public Task<Income?> GetByIdAsync(long id, CancellationToken ct) =>
        db.Incomes.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<IReadOnlyList<CurrencyTotal>> GetTotalsByCurrencyAsync(
        DateOnly from, DateOnly to, CancellationToken ct) =>
        await db.Incomes.AsNoTracking()
            .Where(i => i.ReceivedAt >= from && i.ReceivedAt <= to)
            .GroupBy(i => i.Currency)
            .Select(g => new CurrencyTotal(g.Key, g.Sum(x => x.Amount)))
            .ToListAsync(ct);
}
