using System;
using System.Collections.Generic;
using AdventureWorkApi.Models.Dw;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Data;

public partial class DwDbContext : DbContext
{
    public DwDbContext(DbContextOptions<DwDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DimCustomer> DimCustomers { get; set; }

    public virtual DbSet<DimDate> DimDates { get; set; }

    public virtual DbSet<DimGeography> DimGeographies { get; set; }

    public virtual DbSet<DimProduct> DimProducts { get; set; }

    public virtual DbSet<DimProductCategory> DimProductCategories { get; set; }

    public virtual DbSet<DimProductSubcategory> DimProductSubcategories { get; set; }

    public virtual DbSet<DimSalesTerritory> DimSalesTerritories { get; set; }

    public virtual DbSet<FactInternetSale> FactInternetSales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DimCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerKey).HasName("PK__DimCusto__95011E64FD6162E1");

            entity.ToTable("DimCustomer");

            entity.Property(e => e.AccountNumber).HasMaxLength(10);
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.EmailAddress).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");

            entity.HasOne(d => d.GeographyKeyNavigation).WithMany(p => p.DimCustomers)
                .HasForeignKey(d => d.GeographyKey)
                .HasConstraintName("FK__DimCustom__Geogr__5629CD9C");
        });

        modelBuilder.Entity<DimDate>(entity =>
        {
            entity.HasKey(e => e.DateKey).HasName("PK__DimDate__40DF45E338A48097");

            entity.ToTable("DimDate");

            entity.Property(e => e.DateKey).ValueGeneratedNever();
            entity.Property(e => e.DayName).HasMaxLength(10);
            entity.Property(e => e.MonthName).HasMaxLength(10);
            entity.Property(e => e.QuarterName)
                .HasMaxLength(2)
                .IsFixedLength();
        });

        modelBuilder.Entity<DimGeography>(entity =>
        {
            entity.HasKey(e => e.GeographyKey).HasName("PK__DimGeogr__F81E8E6B6221C85D");

            entity.ToTable("DimGeography");

            entity.Property(e => e.City).HasMaxLength(30);
            entity.Property(e => e.CountryRegionCode).HasMaxLength(3);
            entity.Property(e => e.CountryRegionName).HasMaxLength(50);
            entity.Property(e => e.StateProvinceCode).HasMaxLength(3);
            entity.Property(e => e.StateProvinceName).HasMaxLength(50);
        });

        modelBuilder.Entity<DimProduct>(entity =>
        {
            entity.HasKey(e => e.ProductKey).HasName("PK__DimProdu__A15E99B31CF48FD2");

            entity.ToTable("DimProduct");

            entity.Property(e => e.CategoryName).HasMaxLength(50);
            entity.Property(e => e.Class)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.Color).HasMaxLength(15);
            entity.Property(e => e.ListPrice).HasColumnType("money");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.ProductLine)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.ProductName).HasMaxLength(50);
            entity.Property(e => e.ProductNumber).HasMaxLength(25);
            entity.Property(e => e.StandardCost).HasColumnType("money");
            entity.Property(e => e.Style)
                .HasMaxLength(2)
                .IsFixedLength();
            entity.Property(e => e.SubcategoryName).HasMaxLength(50);

            entity.HasOne(d => d.ProductSubcategoryKeyNavigation).WithMany(p => p.DimProducts)
                .HasForeignKey(d => d.ProductSubcategoryKey)
                .HasConstraintName("FK__DimProduc__Produ__5165187F");
        });

        modelBuilder.Entity<DimProductCategory>(entity =>
        {
            entity.HasKey(e => e.ProductCategoryKey).HasName("PK__DimProdu__4B35CDF00D547874");

            entity.ToTable("DimProductCategory");

            entity.Property(e => e.CategoryName).HasMaxLength(50);
            entity.Property(e => e.ProductCategoryId).HasColumnName("ProductCategoryID");
        });

        modelBuilder.Entity<DimProductSubcategory>(entity =>
        {
            entity.HasKey(e => e.ProductSubcategoryKey).HasName("PK__DimProdu__3D21635C66C1439E");

            entity.ToTable("DimProductSubcategory");

            entity.Property(e => e.ProductSubcategoryId).HasColumnName("ProductSubcategoryID");
            entity.Property(e => e.SubcategoryName).HasMaxLength(50);

            entity.HasOne(d => d.ProductCategoryKeyNavigation).WithMany(p => p.DimProductSubcategories)
                .HasForeignKey(d => d.ProductCategoryKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DimProduc__Produ__4E88ABD4");
        });

        modelBuilder.Entity<DimSalesTerritory>(entity =>
        {
            entity.HasKey(e => e.SalesTerritoryKey).HasName("PK__DimSales__8266AEE95659A785");

            entity.ToTable("DimSalesTerritory");

            entity.Property(e => e.CountryRegionCode).HasMaxLength(3);
            entity.Property(e => e.TerritoryGroup).HasMaxLength(50);
            entity.Property(e => e.TerritoryId).HasColumnName("TerritoryID");
            entity.Property(e => e.TerritoryName).HasMaxLength(50);
        });

        modelBuilder.Entity<FactInternetSale>(entity =>
        {
            entity.HasKey(e => new { e.SalesOrderId, e.SalesOrderDetailId });

            entity.Property(e => e.SalesOrderId).HasColumnName("SalesOrderID");
            entity.Property(e => e.SalesOrderDetailId).HasColumnName("SalesOrderDetailID");
            entity.Property(e => e.Freight).HasColumnType("money");
            entity.Property(e => e.SalesAmount).HasColumnType("money");
            entity.Property(e => e.TaxAmt).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.TotalProductCost).HasColumnType("money");
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.UnitPriceDiscount).HasColumnType("money");

            entity.HasOne(d => d.CustomerKeyNavigation).WithMany(p => p.FactInternetSales)
                .HasForeignKey(d => d.CustomerKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FactInter__Custo__5AEE82B9");

            entity.HasOne(d => d.DueDateKeyNavigation).WithMany(p => p.FactInternetSaleDueDateKeyNavigations)
                .HasForeignKey(d => d.DueDateKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FactInter__DueDa__5DCAEF64");

            entity.HasOne(d => d.OrderDateKeyNavigation).WithMany(p => p.FactInternetSaleOrderDateKeyNavigations)
                .HasForeignKey(d => d.OrderDateKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FactInter__Order__5CD6CB2B");

            entity.HasOne(d => d.ProductKeyNavigation).WithMany(p => p.FactInternetSales)
                .HasForeignKey(d => d.ProductKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FactInter__Produ__5BE2A6F2");

            entity.HasOne(d => d.SalesTerritoryKeyNavigation).WithMany(p => p.FactInternetSales)
                .HasForeignKey(d => d.SalesTerritoryKey)
                .HasConstraintName("FK__FactInter__Sales__5FB337D6");

            entity.HasOne(d => d.ShipDateKeyNavigation).WithMany(p => p.FactInternetSaleShipDateKeyNavigations)
                .HasForeignKey(d => d.ShipDateKey)
                .HasConstraintName("FK__FactInter__ShipD__5EBF139D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
