using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

public partial class AssestDbContext : DbContext
{
    public AssestDbContext()
    {
    }

    public AssestDbContext(DbContextOptions<AssestDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssetDefinition> AssetDefinitions { get; set; }

    public virtual DbSet<AssetMaster> AssetMasters { get; set; }

    public virtual DbSet<AssetType> AssetTypes { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<UserRegistration> UserRegistrations { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

   

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetDefinition>(entity =>
        {
            entity.HasKey(e => e.AdId).HasName("PK__AssetDef__CAA4A627D04EF193");

            entity.ToTable("AssetDefinition");

            entity.Property(e => e.AdId).HasColumnName("ad_id");
            entity.Property(e => e.AdClass)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ad_class");
            entity.Property(e => e.AdName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ad_name");
            entity.Property(e => e.AdTypeId).HasColumnName("ad_type_id");

            entity.HasOne(d => d.AdType).WithMany(p => p.AssetDefinitions)
                .HasForeignKey(d => d.AdTypeId)
                .HasConstraintName("FK__AssetDefi__ad_ty__3D5E1FD2");
        });

        modelBuilder.Entity<AssetMaster>(entity =>
        {
            entity.HasKey(e => e.AmId).HasName("PK__AssetMas__B95A8ED0B6041BE7");

            entity.ToTable("AssetMaster");

            entity.Property(e => e.AmId).HasColumnName("am_id");
            entity.Property(e => e.AmAdId).HasColumnName("am_ad_id");
            entity.Property(e => e.AmAtypeId).HasColumnName("am_atype_id");
            entity.Property(e => e.AmFrom).HasColumnName("am_from");
            entity.Property(e => e.AmMakeId).HasColumnName("am_make_id");
            entity.Property(e => e.AmModel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("am_model");
            entity.Property(e => e.AmMyyear)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("am_myyear");
            entity.Property(e => e.AmPdate).HasColumnName("am_pdate");
            entity.Property(e => e.AmSnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("am_snumber");
            entity.Property(e => e.AmTo).HasColumnName("am_to");
            entity.Property(e => e.AmWarranty)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("am_warranty");

            entity.HasOne(d => d.AmAd).WithMany(p => p.AssetMasters)
                .HasForeignKey(d => d.AmAdId)
                .HasConstraintName("FK__AssetMast__am_ad__49C3F6B7");

            entity.HasOne(d => d.AmAtype).WithMany(p => p.AssetMasters)
                .HasForeignKey(d => d.AmAtypeId)
                .HasConstraintName("FK__AssetMast__am_at__47DBAE45");

            entity.HasOne(d => d.AmMake).WithMany(p => p.AssetMasters)
                .HasForeignKey(d => d.AmMakeId)
                .HasConstraintName("FK__AssetMast__am_ma__48CFD27E");
        });

        modelBuilder.Entity<AssetType>(entity =>
        {
            entity.HasKey(e => e.AtId).HasName("PK__AssetTyp__61F85988886BE6D0");

            entity.ToTable("AssetType");

            entity.Property(e => e.AtId).HasColumnName("at_id");
            entity.Property(e => e.AtName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("at_name");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.LId).HasName("PK__Login__A7C7B6F8512966D1");

            entity.ToTable("Login");

            entity.Property(e => e.LId).HasColumnName("l_id");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PdId).HasName("PK__Purchase__F7562CCF579CC735");

            entity.ToTable("PurchaseOrder");

            entity.Property(e => e.PdId).HasColumnName("pd_id");
            entity.Property(e => e.PdAdId).HasColumnName("pd_ad_id");
            entity.Property(e => e.PdDate).HasColumnName("pd_date");
            entity.Property(e => e.PdDdate).HasColumnName("pd_ddate");
            entity.Property(e => e.PdOrderNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("pd_order_no");
            entity.Property(e => e.PdQty).HasColumnName("pd_qty");
            entity.Property(e => e.PdStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("pd_status");
            entity.Property(e => e.PdTypeId).HasColumnName("pd_type_id");
            entity.Property(e => e.PdVendorId).HasColumnName("pd_vendor_id");

            entity.HasOne(d => d.PdAd).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PdAdId)
                .HasConstraintName("FK__PurchaseO__pd_ad__4316F928");

            entity.HasOne(d => d.PdType).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PdTypeId)
                .HasConstraintName("FK__PurchaseO__pd_ty__440B1D61");

            entity.HasOne(d => d.PdVendor).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PdVendorId)
                .HasConstraintName("FK__PurchaseO__pd_ve__44FF419A");
        });

        modelBuilder.Entity<UserRegistration>(entity =>
        {
            entity.HasKey(e => e.UId).HasName("PK__UserRegi__B51D3DEA5A9F8316");

            entity.ToTable("UserRegistration");

            entity.Property(e => e.UId).HasColumnName("u_id");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LId).HasColumnName("l_id");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.LIdNavigation).WithMany(p => p.UserRegistrations)
                .HasForeignKey(d => d.LId)
                .HasConstraintName("FK__UserRegist__l_id__38996AB5");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VdId).HasName("PK__Vendor__277BC6C056929E8D");

            entity.ToTable("Vendor");

            entity.Property(e => e.VdId).HasColumnName("vd_id");
            entity.Property(e => e.VdAddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("vd_addr");
            entity.Property(e => e.VdAtypeId).HasColumnName("vd_atype_id");
            entity.Property(e => e.VdFrom).HasColumnName("vd_from");
            entity.Property(e => e.VdName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("vd_name");
            entity.Property(e => e.VdTo).HasColumnName("vd_to");
            entity.Property(e => e.VdType)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("vd_type");

            entity.HasOne(d => d.VdAtype).WithMany(p => p.Vendors)
                .HasForeignKey(d => d.VdAtypeId)
                .HasConstraintName("FK__Vendor__vd_atype__403A8C7D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
