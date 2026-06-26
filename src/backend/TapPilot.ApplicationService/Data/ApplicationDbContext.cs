using Microsoft.EntityFrameworkCore;
using TapPilot.ApplicationService.Domain;

namespace TapPilot.ApplicationService.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Application> Applications => Set<Application>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Application>(entity =>
        {
            entity.ToTable("Applications");

            entity.HasKey(application => application.Id);

            entity.Property(application => application.CompanyNumber)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(application => application.CompanyNumber)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(application => application.MonthlyRevenue)
                .HasPrecision(18, 2);

            entity.Property(application => application.RequestedCreditLimit)
                .HasPrecision(18, 2);

            entity.Property(application => application.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(application => application.CreatedAt)
                .IsRequired();

            entity.Property(application => application.UpdatedAt)
                .IsRequired();
        });
    }
}
