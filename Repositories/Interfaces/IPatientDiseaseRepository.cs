using System.Collections.Generic;
using PolyclinicLab.Models;

namespace PolyclinicLab.Repositories.Interfaces
{
    public interface IPatientDiseaseRepository
    {
        IEnumerable<PatientDisease> ReadAll();
        PatientDisease ReadById(int id);
        void CreateRange(IEnumerable<PatientDisease> links);
    }
}
