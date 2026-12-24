using System.Collections.Generic;
using PolyclinicLab.Models;

namespace PolyclinicLab.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        IEnumerable<Doctor> ReadAll();
        Doctor ReadById(int id);
        void Create(Doctor entity);
        void Update(Doctor entity);
        void Delete(int id);
    }
}