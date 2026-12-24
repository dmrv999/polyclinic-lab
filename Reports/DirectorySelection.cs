namespace PolyclinicLab.Reports
{
    /// <summary>Какие справочники выбрал пользователь для отчёта в Word.</summary>
    public class DirectorySelection
    {
        public bool Doctors { get; set; }

        public bool Patients { get; set; }

        public bool Diseases { get; set; }
    }
}
