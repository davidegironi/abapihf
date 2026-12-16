using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using AB.APIHFSample.Model.Entity.Models;

#nullable disable

namespace AB.APIHFSample.Model.Entity.Context
{
    public partial class abapihftestContext : DbContext
    {
        public abapihftestContext()
        {
        }

        public abapihftestContext(DbContextOptions<abapihftestContext> options)
            : base(options)
        {
        }

        public virtual DbSet<table1> table1 { get; set; }
        public virtual DbSet<table2> table2 { get; set; }
        public virtual DbSet<table3> table3 { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["abapihftestConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<table1>(entity =>
            {
                entity.Property(e => e.dtdate).HasColumnType("date");

                entity.Property(e => e.dtdatetime).HasColumnType("datetime");

                entity.Property(e => e.dtdecimal).HasColumnType("decimal(18, 0)");

                entity.Property(e => e.dttext)
                    .IsRequired()
                    .HasColumnType("text");

                entity.Property(e => e.dtvarchar)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<table2>(entity =>
            {
                entity.HasKey(e => new { e.id1, e.id2 });

                entity.Property(e => e.id2).ValueGeneratedOnAdd();

                entity.Property(e => e.value)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<table3>(entity =>
            {
                entity.Property(e => e.dtvarchar)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
