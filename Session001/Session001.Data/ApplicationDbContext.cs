using Microsoft.EntityFrameworkCore;
using Session001.Data.Entities;

namespace Session001.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for Product entities only
        public DbSet<Product> Products { get; set; }

        // DbSets for Inventory/Procurement entities
        public DbSet<Tool> Tools { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<ProcurementOrder> ProcurementOrders { get; set; }
        public DbSet<ProcurementOrderLine> ProcurementOrderLines { get; set; }
        public DbSet<QualityCheck> QualityChecks { get; set; }
        public DbSet<ToolPricingHistory> ToolPricingHistory { get; set; }
        public DbSet<ToolMovement> ToolMovements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure entity relationships and constraints
            ConfigureProduct(modelBuilder);
            ConfigureInventoryEntities(modelBuilder);
        }

        private static void ConfigureProduct(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductID);
                entity.Property(e => e.rowguid).HasDefaultValueSql("(newid())");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => e.rowguid).IsUnique();
                entity.HasIndex(e => e.ProductNumber).IsUnique();
                entity.HasIndex(e => e.Name);
            });
        }

        private static void ConfigureInventoryEntities(ModelBuilder modelBuilder)
        {
            // Tool Configuration
            modelBuilder.Entity<Tool>(entity =>
            {
                entity.HasKey(e => e.ToolID);
                entity.Property(e => e.rowguid).HasDefaultValueSql("(newid())");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => e.rowguid).IsUnique();
                entity.HasIndex(e => e.ToolUID).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.Tools)
                    .HasForeignKey(e => e.SupplierID)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.ProcurementOrder)
                    .WithMany(po => po.Tools)
                    .HasForeignKey(e => e.ProcurementOrderID)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Supplier Configuration
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.SupplierID);
                entity.Property(e => e.rowguid).HasDefaultValueSql("(newid())");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => e.SupplierCode).IsUnique();
                entity.HasIndex(e => e.SupplierName);
            });

            // ProcurementOrder Configuration
            modelBuilder.Entity<ProcurementOrder>(entity =>
            {
                entity.HasKey(e => e.ProcurementOrderID);
                entity.Property(e => e.rowguid).HasDefaultValueSql("(newid())");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => new { e.PONumber, e.SupplierID }).IsUnique();

                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.ProcurementOrders)
                    .HasForeignKey(e => e.SupplierID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ProcurementOrderLine Configuration
            modelBuilder.Entity<ProcurementOrderLine>(entity =>
            {
                entity.HasKey(e => e.ProcurementOrderLineID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");

                entity.HasOne(e => e.ProcurementOrder)
                    .WithMany(po => po.OrderLines)
                    .HasForeignKey(e => e.ProcurementOrderID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // QualityCheck Configuration
            modelBuilder.Entity<QualityCheck>(entity =>
            {
                entity.HasKey(e => e.QualityCheckID);
                entity.Property(e => e.rowguid).HasDefaultValueSql("(newid())");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => e.ToolID);
                entity.HasIndex(e => e.InspectionDate);

                entity.HasOne(e => e.Tool)
                    .WithMany(t => t.QualityChecks)
                    .HasForeignKey(e => e.ToolID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ToolPricingHistory Configuration
            modelBuilder.Entity<ToolPricingHistory>(entity =>
            {
                entity.HasKey(e => e.PricingHistoryID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => e.ToolID);
                entity.HasIndex(e => e.EffectiveDate);

                entity.HasOne(e => e.Tool)
                    .WithMany(t => t.PricingHistory)
                    .HasForeignKey(e => e.ToolID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ToolMovement Configuration
            modelBuilder.Entity<ToolMovement>(entity =>
            {
                entity.HasKey(e => e.MovementID);
                entity.Property(e => e.rowguid).HasDefaultValueSql("(newid())");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
                entity.HasIndex(e => e.ToolID);
                entity.HasIndex(e => e.MovementDate);

                entity.HasOne(e => e.Tool)
                    .WithMany(t => t.ToolMovements)
                    .HasForeignKey(e => e.ToolID)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

    }
}
