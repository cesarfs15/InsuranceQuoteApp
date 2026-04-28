using Microsoft.EntityFrameworkCore;
using InsuranceQuoteApp.Models;

namespace InsuranceQuoteApp.Data
{
    public class QuoteDbContext : DbContext
    {
        public QuoteDbContext(DbContextOptions<QuoteDbContext> options) : base(options) { }

        public DbSet<InsuranceQuote> InsuranceQuotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InsuranceQuote>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ApplicantName).HasMaxLength(300).IsRequired();
                entity.Property(e => e.ContractorLicenseNumber).HasMaxLength(100).IsRequired();
                entity.Property(e => e.StatesOfOperation).HasMaxLength(500).IsRequired();
                entity.Property(e => e.OperationsDescription).HasMaxLength(2000);
                entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Draft");
                entity.Property(e => e.ApplicantEmail).HasMaxLength(300).IsRequired();
                entity.Property(e => e.EstimatedPayroll).HasColumnType("decimal(18,2)");
                entity.Property(e => e.EstimatedSubContractCost).HasColumnType("decimal(18,2)");
                entity.Property(e => e.EstimatedGrossReceipts).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PctGeneralContractor).HasColumnType("decimal(5,2)");
                entity.Property(e => e.PctSubcontractor).HasColumnType("decimal(5,2)");
                entity.Property(e => e.PctConstructionManager).HasColumnType("decimal(5,2)");
                entity.Property(e => e.WorkTypesJson).HasColumnType("nvarchar(max)");
                entity.Property(e => e.RoofingTypesJson).HasColumnType("nvarchar(max)");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
