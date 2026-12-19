using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PolyclinicLab.Enums;

namespace PolyclinicLab.Models
{
    /// <summary>Операция «История болезней» и промежуточная таблица связи «многие-ко-многим» Пациент–Болезнь.</summary>
    public class PatientDisease
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [ForeignKey(nameof(Patient))]
        [Column("PatientId")]
        public int PatientId { get; internal set; }

        [Required]
        [ForeignKey(nameof(Disease))]
        [Column("DiseaseId")]
        public int DiseaseId { get; internal set; }

        [Required]
        [Column("Status")]
        public HealthStatus Status { get; internal set; }

        [Required]
        [Column("RecordDate", TypeName = "date")]
        public DateTime RecordDate { get; internal set; }

        public Patient Patient { get; internal set; }

        public Disease Disease { get; internal set; }

        protected PatientDisease()
        {
        }

        private PatientDisease(int id, int patientId, int diseaseId, HealthStatus status, DateTime recordDate)
        {
            Id = id;
            PatientId = patientId;
            DiseaseId = diseaseId;
            Status = status;
            RecordDate = recordDate;
        }

        public static PatientDisease CreateOperation(int id, int patientId, int diseaseId, HealthStatus status, DateTime recordDate)
        {
            if (patientId <= 0) throw new ArgumentException("Не выбран пациент");
            if (diseaseId <= 0) throw new ArgumentException("Не выбрана болезнь");
            if (recordDate == DateTime.MinValue) throw new ArgumentException("Не указана дата записи");
            return new PatientDisease(id, patientId, diseaseId, status, recordDate);
        }
    }
}
