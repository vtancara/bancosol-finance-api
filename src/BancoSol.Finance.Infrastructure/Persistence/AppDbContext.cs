using BancoSol.Finance.Domain;
using Microsoft.EntityFrameworkCore;

namespace BancoSol.Finance.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Income> Incomes => Set<Income>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Income>(e =>
        {
            // La BD también valida, por si algo entra sin pasar por el dominio
            e.ToTable("incomes", t =>
            {
                t.HasCheckConstraint("ck_incomes_amount_positive", "amount > 0");
                t.HasCheckConstraint("ck_incomes_currency", "currency IN ('BOB','USD')");
                t.HasCheckConstraint("ck_incomes_description", "length(trim(description)) > 0");
                t.HasCheckConstraint("ck_incomes_source", "length(trim(source)) > 0");
            });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(Income.MaxDescriptionLength);
            e.Property(x => x.ReceivedAt).HasColumnName("received_at");
            e.Property(x => x.Source).HasColumnName("source").HasMaxLength(Income.MaxSourceLength);
            e.Property(x => x.Currency).HasColumnName("currency")
                .HasConversion<string>().HasMaxLength(3).IsFixedLength();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            // Cubre la consulta del balance
            e.HasIndex(x => x.ReceivedAt).HasDatabaseName("ix_incomes_received_at")
                .IncludeProperties(x => new { x.Currency, x.Amount });
        });
    }
}
