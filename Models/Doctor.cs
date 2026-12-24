using System;

namespace PolyclinicLab.Models
{
    public class Doctor
    {
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public double RecoveryRate { get; private set; }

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

        internal void SetId(int id) => Id = id;
    }
}