using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyclinicLab.Models
{
    /// <summary>Операция «Приём».</summary>
    public class Visit
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [ForeignKey(nameof(Patient))]
        [Column("PatientId")]
        public int PatientId { get; internal set; }

        [Required]
        [ForeignKey(nameof(Doctor))]
        [Column("DoctorId")]
        public int DoctorId { get; internal set; }

        [Required]
        [Column("VisitDate", TypeName = "timestamp without time zone")]
        public DateTime VisitDate { get; internal set; }

        public Patient Patient { get; internal set; }

        public Doctor Doctor { get; internal set; }

        protected Visit()
        {
        }

        private Visit(int id, int patientId, int doctorId, DateTime visitDate)
        {
            Id = id;
            PatientId = patientId;
            DoctorId = doctorId;
            VisitDate = visitDate;
        }

        public static Visit CreateOperation(int id, int patientId, int doctorId, DateTime visitDate)
        {
            if (patientId <= 0) throw new ArgumentException("Не выбран пациент");
            if (doctorId <= 0) throw new ArgumentException("Не выбран врач");
            if (visitDate == DateTime.MinValue) throw new ArgumentException("Не указана дата приёма");
            return new Visit(id, patientId, doctorId, visitDate);
        }
    }
}
