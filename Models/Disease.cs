using System;

namespace PolyclinicLab.Models
{
    public class Disease
    {
        public int Id { get; private set; }
        public string Name { get; private set; }

        private Disease(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public static Disease CreateEntity(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название пустое");
            return new Disease(id, name);
        }

        internal void SetId(int id) => Id = id;
    }
}