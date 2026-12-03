using System.Net.Http.Json;
using BancoSol.Finance.Application;
using BancoSol.Finance.Domain;
using Microsoft.Extensions.Logging;

namespace BancoSol.Finance.Infrastructure.ExchangeRates;

// CU 4 — Tipo de cambio desde HexaRate
public sealed class HexaRateClient(HttpClient http, ILogger<HexaRateClient> logger) : IExchangeRateProvider
{
    private sealed record Envelope(RateData? Data);
    private sealed record RateData(decimal Mid, int Unit);

    public async Task<ExchangeRate> GetUsdToBobAsync(CancellationToken ct)
    {
        try
        {
            var response = await http.GetFromJsonAsync<Envelope>("api/rates/USD/BOB/latest", ct);
            if (response?.Data is { Mid: > 0 } data)
                return new ExchangeRate("USD", "BOB", data.Mid / Math.Max(data.Unit, 1));

            logger.LogWarning("HexaRate respondió sin una tasa válida.");
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "No se pudo consultar HexaRate.");
        }

        throw new ExchangeRateUnavailableException("El tipo de cambio USD/BOB no está disponible temporalmente.");
    }
}
