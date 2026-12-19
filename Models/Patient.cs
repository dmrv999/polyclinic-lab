using System;
using PolyclinicLab.Enums;

namespace PolyclinicLab.Models
{
    public class Patient
    {
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string ContactInfo { get; private set; }
        public int DoctorId { get; private set; }
        public Symptoms Symptoms { get; private set; }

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

        internal void SetId(int id) => Id = id;
    }
}
