using Microsoft.EntityFrameworkCore;
using TapPilot.RewardsService.Domain;

namespace TapPilot.RewardsService.Data;

public sealed class RewardsDbContext(DbContextOptions<RewardsDbContext> options) : DbContext(options)
{
    public DbSet<Reward> Rewards => Set<Reward>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reward>(entity =>
        {
            entity.ToTable("Rewards");

            entity.HasKey(reward => reward.Id);

            entity.HasIndex(reward => reward.TransactionId)
                .IsUnique();

            entity.HasIndex(reward => reward.CustomerId);

            entity.Property(reward => reward.Amount)
                .HasPrecision(18, 2);

            entity.Property(reward => reward.Currency)
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(reward => reward.PostedAt)
                .IsRequired();
        });
    }
}
