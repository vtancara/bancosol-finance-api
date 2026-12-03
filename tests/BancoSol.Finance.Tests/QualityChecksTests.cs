using BancoSol.Finance.Application;
using BancoSol.Finance.Domain;
using NSubstitute;

namespace BancoSol.Finance.Tests;

// CU 7 — Validación de calidad
public class QualityChecksTests
{
    private const decimal Rate = 6.92m; // fija, para no depender de HexaRate

    [Fact] // Verificación 1
    public async Task Rechaza_un_ingreso_en_EUR()
    {
        var repository = Substitute.For<IIncomeRepository>();
        var request = new CreateIncomeRequest
        {
            Amount = 100m, Description = "Bono", ReceivedAt = new DateOnly(2025, 12, 1),
            Source = "freelance", Currency = "EUR"
        };

        await Assert.ThrowsAsync<DomainValidationException>(
            () => new IncomeService(repository).CreateAsync(request, CancellationToken.None));

        await repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    // Verificación 2: el enunciado dice 5692, pero 3000 + 100 × 6.92 da 3692 (ver README)
    [Fact]
    public void Balance_en_BOB_con_ambas_monedas() =>
        Assert.Equal(3692m, BalanceCalculator.Calculate(
            [new(3000m, Currency.BOB), new(100m, Currency.USD)], Currency.BOB, Rate));

    [Fact] // Verificación 3
    public void Balance_en_USD_con_ambas_monedas() =>
        Assert.Equal(1200m, BalanceCalculator.Calculate(
            [new(6920m, Currency.BOB), new(200m, Currency.USD)], Currency.USD, Rate));
}
