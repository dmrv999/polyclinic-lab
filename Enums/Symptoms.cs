using System;
using System.Collections.Generic;
using System.Linq;

namespace PolyclinicLab.Enums
{
    /// <summary>
    /// Симптомы пациента. Флаговое перечисление: значения - степени двойки,
    /// поэтому у одного пациента может быть сразу несколько симптомов.
    /// </summary>
    [Flags]
    public enum Symptoms
    {
        None = 0,
        Fever = 1,              // температура
        Cough = 2,              // кашель
        Headache = 4,           // головная боль
        SoreThroat = 8,         // боль в горле
        Nausea = 16,            // тошнота
        Weakness = 32,          // слабость
        ShortnessOfBreath = 64  // одышка
    }

    public static class SymptomsExtensions
    {
        /// <summary>Русские названия флагов в порядке отображения.</summary>
        public static readonly List<KeyValuePair<Symptoms, string>> Names = new List<KeyValuePair<Symptoms, string>>
        {
            new KeyValuePair<Symptoms, string>(Symptoms.Fever, "Температура"),
            new KeyValuePair<Symptoms, string>(Symptoms.Cough, "Кашель"),
            new KeyValuePair<Symptoms, string>(Symptoms.Headache, "Головная боль"),
            new KeyValuePair<Symptoms, string>(Symptoms.SoreThroat, "Боль в горле"),
            new KeyValuePair<Symptoms, string>(Symptoms.Nausea, "Тошнота"),
            new KeyValuePair<Symptoms, string>(Symptoms.Weakness, "Слабость"),
            new KeyValuePair<Symptoms, string>(Symptoms.ShortnessOfBreath, "Одышка")
        };

        /// <summary>Строка вида "Температура, Кашель" или "—", если симптомов нет.</summary>
        public static string ToRussian(this Symptoms symptoms)
        {
            if (symptoms == Symptoms.None) return "—";
            return string.Join(", ", Names.Where(n => symptoms.HasFlag(n.Key)).Select(n => n.Value));
        }
    }
}
