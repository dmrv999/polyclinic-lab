using System.Collections.Generic;
using PolyclinicLab.Models;

namespace PolyclinicLab.Repositories.Interfaces
{
    public interface IVisitRepository
    {
        IEnumerable<Visit> ReadAll();
        Visit ReadById(int id);
        void Create(Visit entity);
    }
}
