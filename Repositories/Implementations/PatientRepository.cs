using System.Collections.Generic;
using System.Linq;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class PatientRepository : IPatientRepository
    {
        private readonly List<Patient> _patients = new List<Patient>();
        private int _nextId = 1;

        public IEnumerable<Patient> ReadAll() => _patients;
        public Patient ReadById(int id) => _patients.FirstOrDefault(p => p.Id == id);

        public void Create(Patient entity)
        {
            entity.SetId(_nextId++);
            _patients.Add(entity);
        }

        public void Update(Patient entity)
        {
            var existing = ReadById(entity.Id);
            if (existing != null)
            {
                var index = _patients.IndexOf(existing);
                _patients[index] = entity;
            }
        }

        public void Delete(int id)
        {
            var entity = ReadById(id);
            if (entity != null) _patients.Remove(entity);
        }
    }
}