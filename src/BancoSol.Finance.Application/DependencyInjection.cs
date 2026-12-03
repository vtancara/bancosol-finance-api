using Microsoft.Extensions.DependencyInjection;

namespace BancoSol.Finance.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddScoped<IIncomeService, IncomeService>()
                .AddScoped<IBalanceReportService, BalanceReportService>();
}
