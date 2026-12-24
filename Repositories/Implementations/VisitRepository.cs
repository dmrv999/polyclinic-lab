using System.Collections.Generic;
using System.Linq;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class VisitRepository : IVisitRepository
    {
        private readonly List<Visit> _visits = new List<Visit>();
        private int _nextId = 1;

        public IEnumerable<Visit> ReadAll() => _visits;
        public Visit ReadById(int id) => _visits.FirstOrDefault(v => v.Id == id);

        public void Create(Visit entity)
        {
            entity.SetId(_nextId++);
            _visits.Add(entity);
        }
    }
}
