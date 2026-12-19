using System.Collections.Generic;
using System.Linq;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class DiseaseRepository : IDiseaseRepository
    {
        private readonly List<Disease> _diseases = new List<Disease>();
        private int _nextId = 1;

        public IEnumerable<Disease> ReadAll() => _diseases;
        public Disease ReadById(int id) => _diseases.FirstOrDefault(d => d.Id == id);

        public void Create(Disease entity)
        {
            entity.SetId(_nextId++);
            _diseases.Add(entity);
        }

        public void Update(Disease entity)
        {
            var existing = ReadById(entity.Id);
            if (existing != null)
            {
                var index = _diseases.IndexOf(existing);
                _diseases[index] = entity;
            }
        }

        public void Delete(int id)
        {
            var entity = ReadById(id);
            if (entity != null) _diseases.Remove(entity);
        }
    }
}