using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;

namespace AssetManagementERP.Models;

public partial class AssetManagementErpContext : DbContext
{
    public AssetManagementErpContext()
    {
    }

    public AssetManagementErpContext(DbContextOptions<AssetManagementErpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asset> Assets { get; set; }

    public virtual DbSet<AssetAssignment> AssetAssignments { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Depreciation> Depreciations { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Maintenance> Maintenances { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

    public DbSet<AssetRequest> AssetRequests { get; set; }

    public DbSet<DamageReport> DamageReports { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Location> Locations { get; set; }

    

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Left empty so the app uses appsettings.json instead!
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasKey(e => e.AssetID).HasName("PK__Assets__434923728B44CAEA");

            entity.HasIndex(e => e.AssetTag, "UQ__Assets__89F276AB80599EBF").IsUnique();

            entity.Property(e => e.AssetID).HasColumnName("AssetID");
            entity.Property(e => e.AssetName).HasMaxLength(15);
            entity.Property(e => e.AssetTag).HasMaxLength(30);
            entity.Property(e => e.PO_ID).HasColumnName("PO_ID");
            entity.Property(e => e.PurchaseCost).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasDefaultValue("Available");

            entity.HasOne(d => d.Po).WithMany(p => p.Assets)
                .HasForeignKey(d => d.PO_ID)
                .HasConstraintName("FK_Assets_PO");
        });

        modelBuilder.Entity<AssetAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentID).HasName("PK__AssetAss__32499E572B60B4C3");

            entity.Property(e => e.AssignmentID).HasColumnName("AssignmentID");
            entity.Property(e => e.AssetID).HasColumnName("AssetID");
            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.EmpID).HasColumnName("EmpID");
            entity.Property(e => e.ReturnCondition).HasMaxLength(15);

            entity.HasOne(d => d.Asset).WithMany(p => p.AssetAssignments)
                .HasForeignKey(d => d.AssetID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assign_Assets");

            entity.HasOne(d => d.Emp).WithMany(p => p.AssetAssignments)
                .HasForeignKey(d => d.EmpID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assign_Employees");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptID).HasName("PK__Departme__0148818EBC58DF64");

            entity.Property(e => e.DeptID).HasColumnName("DeptID");
            entity.Property(e => e.BudgetCode).HasMaxLength(10);
            entity.Property(e => e.DeptName).HasMaxLength(50);
        });

        modelBuilder.Entity<Depreciation>(entity =>
        {
            entity.HasKey(e => e.DepreciationID).HasName("PK__Deprecia__DEEBFE297FDC2AEB");

            entity.ToTable("Depreciation");

            entity.Property(e => e.DepreciationID).HasColumnName("DepreciationID");
            entity.Property(e => e.AssetID).HasColumnName("AssetID");
            entity.Property(e => e.CurrentValue).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.IsDisposed).HasDefaultValue(false);
            entity.Property(e => e.SaleAmount).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.SalvageValue)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Asset).WithMany(p => p.Depreciations)
                .HasForeignKey(d => d.AssetID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Depr_Assets");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpID).HasName("PK__Employee__AF2DBA79EF212B36");

            entity.HasIndex(e => e.UserID, "UQ__Employee__1788CCADF4BFE70E").IsUnique();

            entity.HasIndex(e => e.EmpNumber, "UQ__Employee__FA28D5FFD29486E6").IsUnique();

            entity.Property(e => e.EmpID).HasColumnName("EmpID");
            entity.Property(e => e.DeptID).HasColumnName("DeptID");
            entity.Property(e => e.EmpNumber).HasMaxLength(10);
            entity.Property(e => e.FirstName).HasMaxLength(15);
            entity.Property(e => e.LastName).HasMaxLength(15);
            entity.Property(e => e.MiddleName).HasMaxLength(15);
            entity.Property(e => e.Position).HasMaxLength(20);
            entity.Property(e => e.UserID).HasColumnName("UserID");

            entity.HasOne(d => d.Dept).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DeptID)
                .HasConstraintName("FK_Employees_Departments");

            //entity.HasOne(d => d.User).WithOne(p => p.Employee)
            //    .HasForeignKey<Employee>(d => d.UserID)
            //    .HasConstraintName("FK_Employees_Users");
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.HasKey(e => e.MaintenanceID).HasName("PK__Maintena__E60542B5B7C1756F");

            entity.ToTable("Maintenance");

            entity.Property(e => e.MaintenanceID).HasColumnName("MaintenanceID");
            entity.Property(e => e.AssetID).HasColumnName("AssetID");
            entity.Property(e => e.IssueDescription).HasMaxLength(100);
            entity.Property(e => e.RepairCost)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(8, 2)");
            entity.Property(e => e.StartDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Asset).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.AssetID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Maint_Assets");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PO_ID).HasName("PK__Purchase__5ECDB69DC828C972");

            entity.Property(e => e.PO_ID).HasColumnName("PO_ID");
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TotalCost).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.VendorID).HasColumnName("VendorID");
            entity.Property(e => e.ReceivedDate).HasColumnName("ReceivedDate");
            entity.Property(e => e.ReceivedQuantity).HasColumnName("ReceivedQuantity");

            entity.HasOne(d => d.Vendor).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.VendorID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PO_Vendors");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__Users__1788CCAC648BFE2E");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E44D1BF1E1").IsUnique();

            entity.Property(e => e.UserID).HasColumnName("UserID");
            entity.Property(e => e.Fullname).HasMaxLength(25);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(25);
            entity.Property(e => e.Role).HasMaxLength(10);
            entity.Property(e => e.Username).HasMaxLength(20);
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VendorID).HasName("PK__Vendors__FC8618D34893F45D");

            entity.Property(e => e.VendorID).HasColumnName("VendorID");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.ContactPerson).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(12);
            entity.Property(e => e.VendorName).HasMaxLength(20);
        });

        modelBuilder.Entity<AssetRequest>(entity =>
        {
            entity.HasKey(e => e.ID);
            entity.Property(e => e.RequestedByUserID).HasMaxLength(450);
            entity.Property(e => e.ReviewedByUserID).HasMaxLength(450);
            entity.Property(e => e.Status).HasMaxLength(15);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
