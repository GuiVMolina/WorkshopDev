using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WorkshopDev.Domains;

namespace WorkshopDev.Contexts;

public partial class WorkshopDBContext : DbContext
{
    public WorkshopDBContext()
    {
    }

    public WorkshopDBContext(DbContextOptions<WorkshopDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Evento> Evento { get; set; }

    public virtual DbSet<Inscricao> Inscricao { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=WorkshopDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Evento>(entity =>
        {
            entity.HasKey(e => e.EventoID).HasName("PK__Evento__1EEB590105114CCA");

            entity.ToTable(tb => tb.HasTrigger("trg_ExclusaoEvento"));

            entity.Property(e => e.DataEvento).HasColumnType("datetime");
            entity.Property(e => e.LocalEvento)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StatusEvento).HasDefaultValue(true);
        });

        modelBuilder.Entity<Inscricao>(entity =>
        {
            entity.HasKey(e => e.InscricaoID).HasName("PK__Inscrica__CD089C4EF4AF0F5F");

            entity.HasOne(d => d.Evento).WithMany(p => p.Inscricao)
                .HasForeignKey(d => d.EventoID)
                .HasConstraintName("FK__Inscricao__Event__52593CB8");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Inscricao)
                .HasForeignKey(d => d.UsuarioID)
                .HasConstraintName("FK__Inscricao__Usuar__5165187F");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioID).HasName("PK__Usuario__2B3DE79821F26F10");

            entity.ToTable(tb => tb.HasTrigger("trg_ExclusaoUsuario"));

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534EED4522D").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha).HasMaxLength(32);
            entity.Property(e => e.StatusUsuario).HasDefaultValue(true);
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
