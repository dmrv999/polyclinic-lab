using System.Collections.Generic;
using PolyclinicLab.Models;

namespace PolyclinicLab.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        IEnumerable<Patient> ReadAll();
        Patient ReadById(int id);
        void Create(Patient entity);
        void Update(Patient entity);
        void Delete(int id);
    }
}