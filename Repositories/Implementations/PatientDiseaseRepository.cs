using System.Collections.Generic;
using System.Linq;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class PatientDiseaseRepository : IPatientDiseaseRepository
    {
        private readonly List<PatientDisease> _links = new List<PatientDisease>();
        private int _nextId = 1;

        public IEnumerable<PatientDisease> ReadAll() => _links;
        public PatientDisease ReadById(int id) => _links.FirstOrDefault(l => l.Id == id);

        public void Create(PatientDisease entity)
        {
            entity.SetId(_nextId++);
            _links.Add(entity);
        }
    }
}