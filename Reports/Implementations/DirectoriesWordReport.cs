using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using PolyclinicLab.Enums;
using PolyclinicLab.Reports.Builders;
using PolyclinicLab.Reports.Interfaces;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Reports.Implementations
{
    public class DirectoriesWordReport : IDirectoriesWordReport
    {
        private readonly IDoctorRepository _doctorRepo;
        private readonly IPatientRepository _patientRepo;
        private readonly IDiseaseRepository _diseaseRepo;
        private readonly WordBuilder _builder;
        private readonly ILogger<DirectoriesWordReport> _logger;

        public DirectoriesWordReport(IDoctorRepository doctorRepo, IPatientRepository patientRepo,
            IDiseaseRepository diseaseRepo, WordBuilder builder, ILogger<DirectoriesWordReport> logger)
        {
            _doctorRepo = doctorRepo;
            _patientRepo = patientRepo;
            _diseaseRepo = diseaseRepo;
            _builder = builder;
            _logger = logger;
        }

        public void Generate(DirectorySelection selection, string filePath)
        {
            _logger.LogInformation("Отчет Word: врачи={Doctors}, пациенты={Patients}, болезни={Diseases}, файл={File}",
                selection.Doctors, selection.Patients, selection.Diseases, filePath);

            if (!selection.Doctors && !selection.Patients && !selection.Diseases)
            {
                _logger.LogWarning("Отчет Word не сформирован: справочники не выбраны");
                throw new ArgumentException("Выберите хотя бы один справочник");
            }

            try
            {
                if (selection.Doctors) AddDoctors();
                if (selection.Patients) AddPatients();
                if (selection.Diseases) AddDiseases();

                _builder.Save(filePath);
                _logger.LogInformation("Отчет Word сохранен: {File}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчета Word");
                throw;
            }
        }

        private void AddDoctors()
        {
            var rows = _doctorRepo.ReadAll()
                .Select(d => (IList<string>)new List<string> { d.FullName, (d.RecoveryRate * 100).ToString("0") + "%" })
                .ToList();

            _builder.AddHeading("Врачи")
                .AddTable(new List<string> { "ФИО", "Процент выздоровлений" }, rows, new List<int> { 5000, 4000 });
        }

        private void AddPatients()
        {
            var doctors = _doctorRepo.ReadAll().ToList();
            var rows = _patientRepo.ReadAll()
                .Select(p => (IList<string>)new List<string>
                {
                    p.FullName,
                    p.ContactInfo,
                    doctors.FirstOrDefault(d => d.Id == p.DoctorId)?.FullName ?? "?",
                    p.Symptoms.ToRussian()
                })
                .ToList();

            _builder.AddHeading("Пациенты")
                .AddTable(new List<string> { "ФИО", "Контакты", "Врач", "Симптомы" }, rows, new List<int> { 2500, 2200, 2500, 1800 });
        }

        private void AddDiseases()
        {
            var rows = _diseaseRepo.ReadAll()
                .Select(d => (IList<string>)new List<string> { d.Name })
                .ToList();

            _builder.AddHeading("Болезни")
                .AddTable(new List<string> { "Название" }, rows, new List<int> { 9000 });
        }
    }
}
