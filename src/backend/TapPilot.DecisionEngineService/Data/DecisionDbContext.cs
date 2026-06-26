using Microsoft.EntityFrameworkCore;
using TapPilot.DecisionEngineService.Domain;

namespace TapPilot.DecisionEngineService.Data;

public sealed class DecisionDbContext(DbContextOptions<DecisionDbContext> options) : DbContext(options)
{
    public DbSet<Decision> Decisions => Set<Decision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Decision>(entity =>
        {
            entity.ToTable("Decisions");

            entity.HasKey(decision => decision.Id);

            entity.HasIndex(decision => decision.ApplicationId)
                .IsUnique();

            entity.Property(decision => decision.Outcome)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(decision => decision.Reason)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(decision => decision.CreatedAt)
                .IsRequired();
        });
    }
}
