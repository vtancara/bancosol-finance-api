using BancoSol.Finance.Domain;

namespace BancoSol.Finance.Application;

public interface IIncomeService
{
    Task<IncomeResponse> CreateAsync(CreateIncomeRequest request, CancellationToken ct);
    Task<IReadOnlyList<IncomeResponse>> GetAllAsync(CancellationToken ct);
    Task<IncomeResponse> GetByIdAsync(long id, CancellationToken ct);
}

public sealed class IncomeService(IIncomeRepository repository) : IIncomeService
{
    // CU 1 — Registro de ingresos
    public async Task<IncomeResponse> CreateAsync(CreateIncomeRequest request, CancellationToken ct)
    {
        var currency = CurrencyParser.Parse(request.Currency);
        var receivedAt = request.ReceivedAt
            ?? throw new DomainValidationException("La fecha de recepción es obligatoria.");

        var income = Income.Create(request.Amount ?? 0m, request.Description, receivedAt, request.Source, currency);
        await repository.AddAsync(income, ct);
        return IncomeResponse.From(income);
    }

    // CU 2 — Historial completo
    public async Task<IReadOnlyList<IncomeResponse>> GetAllAsync(CancellationToken ct) =>
        (await repository.GetAllAsync(ct)).Select(IncomeResponse.From).ToList();

    // CU 3 — Ingreso específico
    public async Task<IncomeResponse> GetByIdAsync(long id, CancellationToken ct)
    {
        var income = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"No se encontró el ingreso #{id}.");
        return IncomeResponse.From(income);
    }
}
