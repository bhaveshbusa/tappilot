using Microsoft.EntityFrameworkCore;
using TapPilot.AuditService.Domain;

namespace TapPilot.AuditService.Data;

public sealed class AuditDbContext(DbContextOptions<AuditDbContext> options) : DbContext(options)
{
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.ToTable("AuditEvents");

            entity.HasKey(auditEvent => auditEvent.Id);

            entity.HasIndex(auditEvent => auditEvent.EntityId);

            entity.Property(auditEvent => auditEvent.EntityType)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(auditEvent => auditEvent.EventType)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(auditEvent => auditEvent.PayloadJson)
                .IsRequired();

            entity.Property(auditEvent => auditEvent.CreatedAt)
                .IsRequired();
        });
    }
}
