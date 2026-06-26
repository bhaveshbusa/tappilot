using Microsoft.EntityFrameworkCore;
using TapPilot.CardService.Domain;

namespace TapPilot.CardService.Data;

public sealed class CardDbContext(DbContextOptions<CardDbContext> options) : DbContext(options)
{
    public DbSet<Card> Cards => Set<Card>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>(entity =>
        {
            entity.ToTable("Cards");

            entity.HasKey(card => card.Id);

            entity.HasIndex(card => card.ApplicationId)
                .IsUnique();

            entity.HasIndex(card => card.CustomerId);

            entity.Property(card => card.CreatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");

            entity.HasKey(transaction => transaction.Id);

            entity.Property(transaction => transaction.MerchantName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(transaction => transaction.Amount)
                .HasPrecision(18, 2);

            entity.Property(transaction => transaction.Currency)
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(transaction => transaction.CapturedAt)
                .IsRequired();
        });
    }
}
