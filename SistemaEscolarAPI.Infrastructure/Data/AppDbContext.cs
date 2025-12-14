using Microsoft.EntityFrameworkCore;
using SistemaEscolarAPI.Domain.Entities;

namespace SistemaEscolarAPI.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Colegio> Colegios => Set<Colegio>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Materia> Materias => Set<Materia>();
        public DbSet<Calificacion> Calificaciones => Set<Calificacion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // COLEGIO
            // =========================
            modelBuilder.Entity<Colegio>(entity =>
            {
                entity.Property(e => e.Nombre)
                      .HasMaxLength(256)
                      .IsRequired();

                entity.Property(e => e.TipoColegio)
                      .HasMaxLength(64)
                      .IsRequired();

                entity.HasIndex(e => e.Nombre)
                      .IsUnique();
            });

            // =========================
            // USUARIO
            // =========================
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.NombreCompleto)
                      .HasMaxLength(256)
                      .IsRequired();

                entity.Property(e => e.Username)
                      .HasMaxLength(128)
                      .IsRequired();

                entity.Property(e => e.Password)
                      .HasMaxLength(128)
                      .IsRequired();

                entity.Property(e => e.CorreoElectronico)
                      .HasMaxLength(256)
                      .IsRequired();

                entity.Property(e => e.Rol)
                      .HasMaxLength(32)
                      .IsRequired();

                entity.HasIndex(e => e.Username)
                      .IsUnique();
            });

            // =========================
            // MATERIA
            // =========================
            modelBuilder.Entity<Materia>(entity =>
            {
                entity.Property(e => e.Nombre)
                      .HasMaxLength(256)
                      .IsRequired();

                entity.Property(e => e.Area)
                      .HasMaxLength(128);

                entity.Property(e => e.DocenteAsignado)
                      .HasMaxLength(512);

                entity.Property(e => e.Curso)
                      .HasMaxLength(64);

                entity.Property(e => e.Paralelo)
                      .HasMaxLength(16);

                entity.HasIndex(e => e.Nombre)
                      .IsUnique();
            });

            // =========================
            // CALIFICACIONES
            // =========================
            modelBuilder.Entity<Calificacion>(entity =>
            {
                entity.Property(e => e.Valor)
                      .HasPrecision(5, 2)
                      .IsRequired();
            });
        }
    }
}
