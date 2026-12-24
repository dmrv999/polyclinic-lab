using System.Collections.Generic;
using PolyclinicLab.Models;

namespace PolyclinicLab.Repositories.Interfaces
{
    public interface IDiseaseRepository
    {
        IEnumerable<Disease> ReadAll();
        Disease ReadById(int id);
        void Create(Disease entity);
        void Update(Disease entity);
        void Delete(int id);
    }
}