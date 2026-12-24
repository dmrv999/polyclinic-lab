namespace PolyclinicLab.Enums
{
    /// <summary>Статус лечения болезни у пациента. Обычное перечисление: одно значение за раз.</summary>
    public enum HealthStatus
    {
        InTreatment = 0,
        Recovered = 1
    }

    public static class HealthStatusExtensions
    {
        public static string ToRussian(this HealthStatus status)
        {
            switch (status)
            {
                case HealthStatus.InTreatment: return "На лечении";
                case HealthStatus.Recovered: return "Выздоровел";
                default: return "—";
            }
        }
    }
}
