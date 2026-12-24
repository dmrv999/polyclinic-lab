using System;
using PolyclinicLab.Enums;

namespace PolyclinicLab.Models
{
    public class PatientDisease
    {
        public int Id { get; private set; }
        public int PatientId { get; private set; }
        public int DiseaseId { get; private set; }
        public HealthStatus Status { get; private set; }

        private PatientDisease(int id, int patientId, int diseaseId, HealthStatus status)
        {
            Id = id;
            PatientId = patientId;
            DiseaseId = diseaseId;
            Status = status;
        }

        public static PatientDisease CreateOperation(int id, int patientId, int diseaseId, HealthStatus status)
        {
            if (patientId <= 0) throw new ArgumentException("Не выбран пациент");
            if (diseaseId <= 0) throw new ArgumentException("Не выбрана болезнь");
            return new PatientDisease(id, patientId, diseaseId, status);
        }

        internal void SetId(int id) => Id = id;
    }
}
