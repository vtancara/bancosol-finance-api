using BancoSol.Finance.Application;
using BancoSol.Finance.Infrastructure.ExchangeRates;
using BancoSol.Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace BancoSol.Finance.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(ResolveConnectionString(config)));
        services.AddScoped<IIncomeRepository, IncomeRepository>();
        var baseUrl = config["ExchangeRate:BaseUrl"] ?? "https://hexarate.paikama.co/";
        services.AddHttpClient<IExchangeRateProvider, HexaRateClient>(c =>
        {
            c.BaseAddress = new Uri(baseUrl);
            c.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }

    // Railway y Docker entregan DATABASE_URL como URI, y Npgsql no entiende ese formato
    public static string ResolveConnectionString(IConfiguration config)
    {
        var url = config["DATABASE_URL"];
        if (string.IsNullOrWhiteSpace(url))
        {
            var connectionString = config.GetConnectionString("Default");
            return !string.IsNullOrWhiteSpace(connectionString)
                ? connectionString
                : throw new InvalidOperationException("Falta DATABASE_URL o ConnectionStrings:Default.");
        }

        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(':', 2);
        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            Database = uri.AbsolutePath.TrimStart('/'),
            SslMode = SslMode.Prefer
        }.ConnectionString;
    }
}
