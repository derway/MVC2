using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace App2.Models.Db;

public partial class MvcDbContext : DbContext
{
    public MvcDbContext(DbContextOptions<MvcDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ACTION_LOG> ACTION_LOGs { get; set; }

    public virtual DbSet<ADOPTION_RECORD> ADOPTION_RECORDs { get; set; }

    public virtual DbSet<ATTACHMENT> ATTACHMENTs { get; set; }

    public virtual DbSet<ATTACHMENT_TYPE> ATTACHMENT_TYPEs { get; set; }

    public virtual DbSet<CATEGORY> CATEGORies { get; set; }

    public virtual DbSet<CHANGE_RECORD> CHANGE_RECORDs { get; set; }

    public virtual DbSet<COLLECTION> COLLECTIONs { get; set; }

    public virtual DbSet<DEPARTMENT> DEPARTMENTs { get; set; }

    public virtual DbSet<EXHIBITION_RECORD> EXHIBITION_RECORDs { get; set; }

    public virtual DbSet<FUNCTION_INFO> FUNCTION_INFOs { get; set; }

    public virtual DbSet<GROUP_FUNCTION> GROUP_FUNCTIONs { get; set; }

    public virtual DbSet<GROUP_INFO> GROUP_INFOs { get; set; }

    public virtual DbSet<INVENTORY_METHOD> INVENTORY_METHODs { get; set; }

    public virtual DbSet<INVENTORY_RECORD> INVENTORY_RECORDs { get; set; }

    public virtual DbSet<LOAN_RECORD> LOAN_RECORDs { get; set; }

    public virtual DbSet<MENU_INFO> MENU_INFOs { get; set; }

    public virtual DbSet<REPAIR_RECORD> REPAIR_RECORDs { get; set; }

    public virtual DbSet<SIGNATURE> SIGNATUREs { get; set; }

    public virtual DbSet<STORE> STOREs { get; set; }

    public virtual DbSet<STORE_CURRENT_TYPE> STORE_CURRENT_TYPEs { get; set; }

    public virtual DbSet<STORE_LOCATION_TYPE> STORE_LOCATION_TYPEs { get; set; }

    public virtual DbSet<STORE_MODE> STORE_MODEs { get; set; }

    public virtual DbSet<USER_DEPT> USER_DEPTs { get; set; }

    public virtual DbSet<USER_GROUP> USER_GROUPs { get; set; }

    public virtual DbSet<USER_INFO> USER_INFOs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ACTION_LOG>(entity =>
        {
            entity.HasKey(e => e.ACTION_LOG_ID);

            entity.ToTable("ACTION_LOG");

            entity.Property(e => e.ACTION_DATE).HasColumnType("datetime");
            entity.Property(e => e.ACTION_KEY).HasMaxLength(50);
            entity.Property(e => e.ACTION_REMARK).HasMaxLength(200);
            entity.Property(e => e.ACTION_TYPE).HasMaxLength(50);
            entity.Property(e => e.ACTION_USER).HasMaxLength(50);
            entity.Property(e => e.ACTION_USER_ID).HasMaxLength(10);
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<ADOPTION_RECORD>(entity =>
        {
            entity.HasKey(e => e.ADOPTION_RECORD_ID);

            entity.ToTable("ADOPTION_RECORD");

            entity.Property(e => e.ADOPTION_USER).HasMaxLength(50);
            entity.Property(e => e.BEGIN_DATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.END_DATE).HasColumnType("datetime");
            entity.Property(e => e.REMARK).HasMaxLength(200);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<ATTACHMENT>(entity =>
        {
            entity.HasKey(e => e.ATT_ID);

            entity.ToTable("ATTACHMENT");

            entity.Property(e => e.ATT_CONTENT_TYPE).HasMaxLength(50);
            entity.Property(e => e.ATT_DESCRIPTION).HasMaxLength(200);
            entity.Property(e => e.ATT_EXTNAME).HasMaxLength(50);
            entity.Property(e => e.ATT_FILENAME).HasMaxLength(50);
            entity.Property(e => e.ATT_PATH).HasMaxLength(300);
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<ATTACHMENT_TYPE>(entity =>
        {
            entity.HasKey(e => e.ATT_TYPE_ID);

            entity.ToTable("ATTACHMENT_TYPE");

            entity.Property(e => e.ATT_TYPE_NAME).HasMaxLength(50);
        });

        modelBuilder.Entity<CATEGORY>(entity =>
        {
            entity.HasKey(e => e.CATEGORY_ID);

            entity.ToTable("CATEGORY");

            entity.Property(e => e.CATEGORY_NAME).HasMaxLength(50);
        });

        modelBuilder.Entity<CHANGE_RECORD>(entity =>
        {
            entity.HasKey(e => e.CHANGE_RECORD_ID);

            entity.ToTable("CHANGE_RECORD");

            entity.Property(e => e.CHANGE_DATE).HasColumnType("datetime");
            entity.Property(e => e.CHANGE_REASON).HasMaxLength(50);
            entity.Property(e => e.CHANGE_RECORD_NO).HasMaxLength(50);
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.STORE_FROM).HasMaxLength(100);
            entity.Property(e => e.STORE_TO).HasMaxLength(100);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<COLLECTION>(entity =>
        {
            entity.HasKey(e => e.CID);

            entity.ToTable("COLLECTION");

            entity.Property(e => e.AUTHOR_CH).HasMaxLength(50);
            entity.Property(e => e.AUTHOR_EN).HasMaxLength(50);
            entity.Property(e => e.COLLECTION_NO).HasMaxLength(15);
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.INTERPRETATION).HasMaxLength(250);
            entity.Property(e => e.MATERIAL).HasMaxLength(200);
            entity.Property(e => e.NAME_CH).HasMaxLength(50);
            entity.Property(e => e.NAME_EN).HasMaxLength(100);
            entity.Property(e => e.PERIOD).HasMaxLength(20);
            entity.Property(e => e.REMARK).HasMaxLength(300);
            entity.Property(e => e.SIZE_HEIGHT).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SIZE_LENGTH).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SIZE_REMARK).HasMaxLength(100);
            entity.Property(e => e.SIZE_WIDTH).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.STATUS).HasMaxLength(50);
            entity.Property(e => e.STORE_DATE).HasColumnType("datetime");
            entity.Property(e => e.STORE_MODE_REMARK).HasMaxLength(200);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
            entity.Property(e => e.WEIGHT).HasMaxLength(100);
            entity.Property(e => e.XRF_TEST_DATE).HasColumnType("datetime");
        });

        modelBuilder.Entity<DEPARTMENT>(entity =>
        {
            entity.HasKey(e => e.DEPARTMENT_ID);

            entity.ToTable("DEPARTMENT");

            entity.Property(e => e.DEPARTMENT_NAME).HasMaxLength(10);
        });

        modelBuilder.Entity<EXHIBITION_RECORD>(entity =>
        {
            entity.HasKey(e => e.EXHIBITION_RECORD_ID);

            entity.ToTable("EXHIBITION_RECORD");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.EXHIBITION_DATE_END).HasColumnType("datetime");
            entity.Property(e => e.EXHIBITION_DATE_START).HasColumnType("datetime");
            entity.Property(e => e.EXHIBITION_NAME).HasMaxLength(50);
            entity.Property(e => e.EXHIBITION_PLACE)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.EXHIBITION_REASON).HasMaxLength(100);
            entity.Property(e => e.EXHIBITION_RECORD_NO).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<FUNCTION_INFO>(entity =>
        {
            entity.HasKey(e => e.FUNCTION_INFO_SEQ_ID);

            entity.ToTable("FUNCTION_INFO");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.FUNCTION_ACTION).HasMaxLength(100);
            entity.Property(e => e.FUNCTION_NAME).HasMaxLength(100);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<GROUP_FUNCTION>(entity =>
        {
            entity.HasKey(e => e.GROUP_FUNCTION_ID);

            entity.ToTable("GROUP_FUNCTION");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<GROUP_INFO>(entity =>
        {
            entity.HasKey(e => e.GROUP_INFO_ID);

            entity.ToTable("GROUP_INFO");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.DESCRIPTION).HasMaxLength(100);
            entity.Property(e => e.GROUP_INFO_NAME).HasMaxLength(100);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<INVENTORY_METHOD>(entity =>
        {
            entity.HasKey(e => e.INVENTORY_METHOD_ID);

            entity.ToTable("INVENTORY_METHOD");

            entity.Property(e => e.INVENTORY_METHOD_NAME).HasMaxLength(50);
        });

        modelBuilder.Entity<INVENTORY_RECORD>(entity =>
        {
            entity.HasKey(e => e.INVENTORY_RECORD_ID);

            entity.ToTable("INVENTORY_RECORD");

            entity.Property(e => e.CREATEDDATE)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.INVENTORY_RESULT).HasMaxLength(100);
            entity.Property(e => e.INVENTORY_STAFF).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<LOAN_RECORD>(entity =>
        {
            entity.HasKey(e => e.LOAN_RECORD_ID);

            entity.ToTable("LOAN_RECORD");

            entity.Property(e => e.BEGIN_DATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.END_DATE).HasColumnType("datetime");
            entity.Property(e => e.LOAN_REASON).HasMaxLength(50);
            entity.Property(e => e.LOAN_RECORD_NO).HasMaxLength(50);
            entity.Property(e => e.LOAN_USER).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<MENU_INFO>(entity =>
        {
            entity.HasKey(e => e.MENU_INFO_SEQ_ID);

            entity.ToTable("MENU_INFO");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.MENU_INFO_NAME).HasMaxLength(100);
            entity.Property(e => e.MENU_URL).HasMaxLength(200);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<REPAIR_RECORD>(entity =>
        {
            entity.HasKey(e => e.REPAIR_RECORD_ID);

            entity.ToTable("REPAIR_RECORD");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.REPAIR_DATE).HasColumnType("datetime");
            entity.Property(e => e.REPAIR_RECORD_NO).HasMaxLength(50);
            entity.Property(e => e.REPAIR_REMARK).HasMaxLength(50);
            entity.Property(e => e.REPAIR_USER).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<SIGNATURE>(entity =>
        {
            entity.HasKey(e => e.SIGNATURE_ID);

            entity.ToTable("SIGNATURE");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.DESCRIPTION).HasMaxLength(300);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<STORE>(entity =>
        {
            entity.HasKey(e => e.STORE_ID).HasName("PK_STOREHOUSE");

            entity.ToTable("STORE");

            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.DISABLED_DATE).HasColumnType("datetime");
            entity.Property(e => e.INSURANCE).HasMaxLength(200);
            entity.Property(e => e.STORE_CURRENT_REMARK).HasMaxLength(200);
            entity.Property(e => e.STORE_LOCATION_AREA).HasMaxLength(50);
            entity.Property(e => e.STORE_LOCATION_LAYER).HasMaxLength(50);
            entity.Property(e => e.STORE_LOCATION_REMARK).HasMaxLength(200);
            entity.Property(e => e.STORE_LOCATION_ROW).HasMaxLength(50);
            entity.Property(e => e.STORE_LOCATION_SHELF).HasMaxLength(50);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
        });

        modelBuilder.Entity<STORE_CURRENT_TYPE>(entity =>
        {
            entity.HasKey(e => e.STORE_CURRENT_TYPE_ID);

            entity.ToTable("STORE_CURRENT_TYPE");

            entity.Property(e => e.STORE_CURRENT_TYPE_NAME).HasMaxLength(50);
        });

        modelBuilder.Entity<STORE_LOCATION_TYPE>(entity =>
        {
            entity.HasKey(e => e.STORE_LOCATION_TYPE_ID);

            entity.ToTable("STORE_LOCATION_TYPE");

            entity.Property(e => e.STORE_LOCATION_TYPE_NAME).HasMaxLength(50);
        });

        modelBuilder.Entity<STORE_MODE>(entity =>
        {
            entity.HasKey(e => e.STORE_MODE_ID);

            entity.ToTable("STORE_MODE");

            entity.Property(e => e.STORE_MODE_NAME).HasMaxLength(50);
        });

        modelBuilder.Entity<USER_DEPT>(entity =>
        {
            entity.HasKey(e => e.USER_DEPT_ID);

            entity.ToTable("USER_DEPT");
        });

        modelBuilder.Entity<USER_GROUP>(entity =>
        {
            entity.HasKey(e => e.USER_GROUP_ID);

            entity.ToTable("USER_GROUP");
        });

        modelBuilder.Entity<USER_INFO>(entity =>
        {
            entity.HasKey(e => e.USER_SEQ_ID);

            entity.ToTable("USER_INFO");

            entity.Property(e => e.BIRTH).HasColumnType("datetime");
            entity.Property(e => e.CELLPHONE).HasMaxLength(10);
            entity.Property(e => e.CREATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.CREATEDIP).HasMaxLength(50);
            entity.Property(e => e.CREATEDUSER).HasMaxLength(50);
            entity.Property(e => e.EMAIL).HasMaxLength(50);
            entity.Property(e => e.JOB_TITLE).HasMaxLength(20);
            entity.Property(e => e.LAST_LOGIN).HasColumnType("datetime");
            entity.Property(e => e.NAME).HasMaxLength(50);
            entity.Property(e => e.NATIONAL_ID).HasMaxLength(10);
            entity.Property(e => e.PASSWORD).HasMaxLength(200);
            entity.Property(e => e.PHONE).HasMaxLength(10);
            entity.Property(e => e.UPDATEDDATE).HasColumnType("datetime");
            entity.Property(e => e.UPDATEDIP).HasMaxLength(50);
            entity.Property(e => e.UPDATEDUSER).HasMaxLength(50);
            entity.Property(e => e.USER_ID).HasMaxLength(10);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
