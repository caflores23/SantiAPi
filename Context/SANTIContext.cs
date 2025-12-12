using Microsoft.EntityFrameworkCore;
using SANTI_API.Models;

namespace SANTI_API.Context
{
    public partial class SANTIContext : DbContext
    {
        public SANTIContext()
        {
        }

        public SANTIContext(DbContextOptions<SANTIContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Usuario> Usuarios { get; set; }
        public virtual DbSet<CmeCitaMedica> CmeCitaMedicas { get; set; }
        public virtual DbSet<MedMedico> MedMedicos { get; set; }
        public virtual DbSet<PacPaciente> PacPacientes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Modern_Spanish_CI_AS");

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.Contrasena)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NombreUsuario)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Rol)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<CmeCitaMedica>(entity =>
            {
                entity.HasKey(e => e.IdCitaMedica);

                entity.ToTable("cme_citaMedica");

                entity.Property(e => e.Estado)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FechaHora).HasColumnType("datetime");

                entity.Property(e => e.Motivo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Observaciones)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.TipoCita)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Doctor)
                    .WithMany(p => p.CmeCitaMedicas)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_cme_citaMedica_med_medico");

                entity.HasOne(d => d.Paciente)
                    .WithMany(p => p.CmeCitaMedicas)
                    .HasForeignKey(d => d.PacienteId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_cme_citaMedica_pac_paciente");
            });

            modelBuilder.Entity<MedMedico>(entity =>
            {
                entity.HasKey(e => e.IdMedico);

                entity.ToTable("med_medico");

                entity.Property(e => e.Especialidad)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.NombreCompleto)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroDocumento)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Telefono)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<PacPaciente>(entity =>
            {
                entity.HasKey(e => e.IdPaciente);

                entity.ToTable("pac_paciente");

                entity.Property(e => e.Correo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FechaNacimiento).HasColumnType("date");

                entity.Property(e => e.NombreCompleto)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroDocumento)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Telefono)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
