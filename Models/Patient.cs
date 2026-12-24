using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PolyclinicLab.Enums;

namespace PolyclinicLab.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("FullName")]
        public string FullName { get; internal set; }

        [Column("ContactInfo")]
        public string ContactInfo { get; internal set; }

        [Required]
        [ForeignKey(nameof(Doctor))]
        [Column("DoctorId")]
        public int DoctorId { get; internal set; }

        [Column("Symptoms")]
        public Symptoms Symptoms { get; internal set; }

        public Doctor Doctor { get; internal set; }

        public ICollection<Visit> Visits { get; internal set; } = new List<Visit>();

        public ICollection<PatientDisease> PatientDiseases { get; internal set; } = new List<PatientDisease>();

        protected Patient()
        {
        }

        private Patient(int id, string fullName, string contactInfo, int doctorId, Symptoms symptoms)
        {
            Id = id;
            FullName = fullName;
            ContactInfo = contactInfo;
            DoctorId = doctorId;
            Symptoms = symptoms;
        }

        public static Patient CreateEntity(int id, string fullName, string contactInfo, int doctorId, Symptoms symptoms = Symptoms.None)
        {
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("ФИО пустое");
            if (contactInfo == null) throw new ArgumentNullException(nameof(contactInfo));
            if (doctorId <= 0) throw new ArgumentException("Не выбран врач");
            return new Patient(id, fullName, contactInfo, doctorId, symptoms);
        }
    }
}
