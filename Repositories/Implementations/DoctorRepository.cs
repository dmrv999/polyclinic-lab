using System.Collections.Generic;
using System.Linq;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly List<Doctor> _doctors = new List<Doctor>();
        private int _nextId = 1;

        public IEnumerable<Doctor> ReadAll() => _doctors;
        public Doctor ReadById(int id) => _doctors.FirstOrDefault(d => d.Id == id);

        public void Create(Doctor entity)
        {
            entity.SetId(_nextId++);
            _doctors.Add(entity);
        }

        public void Update(Doctor entity)
        {
            var existing = ReadById(entity.Id);
            if (existing != null)
            {
                var index = _doctors.IndexOf(existing);
                _doctors[index] = entity;
            }
        }

        public void Delete(int id)
        {
            var entity = ReadById(id);
            if (entity != null) _doctors.Remove(entity);
        }
    }
}