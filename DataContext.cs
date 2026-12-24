using Microsoft.EntityFrameworkCore;
using PolyclinicLab.Models;

namespace PolyclinicLab
{
    public class DataContext : DbContext
    {
        public DbSet<Doctor> Doctors { get; set; }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<Disease> Diseases { get; set; }

        public DbSet<PatientDisease> PatientDiseases { get; set; }

        public DbSet<Visit> Visits { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=polyclinic_db;Username=postgres;Password=Mardaev12121973");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Один-ко-многим: врач -> пациенты (удалить врача с пациентами нельзя)
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Doctor)
                .WithMany(d => d.Patients)
                .HasForeignKey(p => p.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Один-ко-многим: врач -> приёмы
            modelBuilder.Entity<Visit>()
                .HasOne(v => v.Doctor)
                .WithMany(d => d.Visits)
                .HasForeignKey(v => v.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Один-ко-многим: пациент -> приёмы
            modelBuilder.Entity<Visit>()
                .HasOne(v => v.Patient)
                .WithMany(p => p.Visits)
                .HasForeignKey(v => v.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Многие-ко-многим: пациент <-> болезнь через промежуточную таблицу PatientDisease
            modelBuilder.Entity<PatientDisease>()
                .HasKey(pd => pd.Id);

            modelBuilder.Entity<PatientDisease>()
                .HasOne(pd => pd.Patient)
                .WithMany(p => p.PatientDiseases)
                .HasForeignKey(pd => pd.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PatientDisease>()
                .HasOne(pd => pd.Disease)
                .WithMany(d => d.PatientDiseases)
                .HasForeignKey(pd => pd.DiseaseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
