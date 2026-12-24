using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyclinicLab.Models
{
    public class Disease
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("Name")]
        public string Name { get; internal set; }

        public ICollection<PatientDisease> PatientDiseases { get; internal set; } = new List<PatientDisease>();

        protected Disease()
        {
        }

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
    }
}
