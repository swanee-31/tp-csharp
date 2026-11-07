using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace IPI_Link_SGBD_Async.Models;

public partial class MonContextGenere : DbContext
{
    public MonContextGenere()
    {
    }

    public MonContextGenere(DbContextOptions<MonContextGenere> options)
        : base(options)
    {
    }

    public virtual DbSet<Fonction> Fonctions { get; set; }

    public virtual DbSet<Person> People { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=IPI;Username=postgres;Password=coswanee");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fonction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("fonction_pkey");

            entity.ToTable("fonction");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Fname)
                .HasMaxLength(25)
                .HasColumnName("fname");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("person_pkey");

            entity.ToTable("person");

            entity.HasIndex(e => e.Id, "iperson").HasAnnotation("Npgsql:StorageParameter:deduplicate_items", "true");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Fct)
                .HasDefaultValue(0)
                .HasComment("linked to fonction.pkey")
                .HasColumnName("fct");
            entity.Property(e => e.Firstname)
                .HasMaxLength(30)
                .HasColumnName("firstname");
            entity.Property(e => e.Lastname)
                .HasMaxLength(40)
                .HasColumnName("lastname");

            entity.HasOne(d => d.FctNavigation).WithMany(p => p.People)
                .HasForeignKey(d => d.Fct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("personToFct");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
