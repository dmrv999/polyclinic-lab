using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyclinicLab.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("FullName")]
        public string FullName { get; internal set; }

        [Required]
        [Column("RecoveryRate")]
        public double RecoveryRate { get; internal set; }

        public ICollection<Patient> Patients { get; internal set; } = new List<Patient>();

        public ICollection<Visit> Visits { get; internal set; } = new List<Visit>();

        protected Doctor()
        {
        }

        private Doctor(int id, string fullName, double recoveryRate)
        {
            Id = id;
            FullName = fullName;
            RecoveryRate = recoveryRate;
        }

        public static Doctor CreateEntity(int id, string fullName, double recoveryRate)
        {
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("ФИО пустое");
            if (recoveryRate < 0 || recoveryRate > 1) throw new ArgumentException("Процент от 0 до 1");
            return new Doctor(id, fullName, recoveryRate);
        }
    }
}
