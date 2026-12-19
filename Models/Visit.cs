using System;

namespace PolyclinicLab.Models
{
    public class Visit
    {
        public int Id { get; private set; }
        public int PatientId { get; private set; }
        public int DoctorId { get; private set; }
        public DateTime VisitDate { get; private set; }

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

        internal void SetId(int id) => Id = id;
    }
}
