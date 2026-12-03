using BancoSol.Finance.Api;
using BancoSol.Finance.Api.Swagger;
using BancoSol.Finance.Application;
using BancoSol.Finance.Infrastructure;
using BancoSol.Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(ValidationResponses.ConfigureMvc)
    .ConfigureApiBehaviorOptions(ValidationResponses.ConfigureApiBehavior);
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BancoSol · Finanzas Personales API",
        Version = "v1",
        Description = "Registro de ingresos en BOB/USD y balance consolidado."
    });
    foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "BancoSol.*.xml"))
        options.IncludeXmlComments(xml);
    options.OperationFilter<ProblemExampleFilter>();
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(); // para que 404, 405 y 415 también salgan como Problem Details
app.UseCors();

// CU 6 — Swagger queda activo también en producción
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.EnableTryItOutByDefault();
});

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// Con una sola instancia basta con migrar al arrancar
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.Run();
