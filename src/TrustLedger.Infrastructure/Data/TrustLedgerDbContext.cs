using Microsoft.EntityFrameworkCore;
using TrustLedger.Core.Entities;

namespace TrustLedger.Infrastructure.Data;

public class TrustLedgerDbContext : DbContext
{
    public TrustLedgerDbContext(DbContextOptions<TrustLedgerDbContext> options)
        : base(options) { }

    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<ComplianceDocument> ComplianceDocuments => Set<ComplianceDocument>();
    public DbSet<Endorsement> Endorsements => Set<Endorsement>();
    public DbSet<ScoreEvent> ScoreEvents => Set<ScoreEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Business>(b =>
        {
            b.Property(x => x.Name).HasMaxLength(150).IsRequired();
            b.Property(x => x.Area).HasMaxLength(100);
            b.Property(x => x.OwnerName).HasMaxLength(150);
            b.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<ComplianceDocument>(d =>
        {
            d.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            d.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Endorsement>(e =>
        {
            e.Property(x => x.EndorserType).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Comment).HasMaxLength(500);
        });

        modelBuilder.Entity<ScoreEvent>(s =>
        {
            s.Property(x => x.RuleCode).HasMaxLength(50).IsRequired();
            s.Property(x => x.Reason).HasMaxLength(300).IsRequired();
            s.HasIndex(x => new { x.BusinessId, x.CreatedAt });
        });
    }
}
