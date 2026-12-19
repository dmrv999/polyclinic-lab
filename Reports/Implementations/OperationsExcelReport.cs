using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using PolyclinicLab.Enums;
using PolyclinicLab.Models;
using PolyclinicLab.Reports.Builders;
using PolyclinicLab.Reports.Interfaces;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Reports.Implementations
{
    /// <summary>Отчет по справочнику «Пациент», который участвует в двух операциях: «История болезней» и «Приём».</summary>
    public class OperationsExcelReport : IOperationsExcelReport
    {
        private readonly IPatientRepository _patientRepo;
        private readonly IDoctorRepository _doctorRepo;
        private readonly IDiseaseRepository _diseaseRepo;
        private readonly IPatientDiseaseRepository _linkRepo;
        private readonly IVisitRepository _visitRepo;
        private readonly ExcelBuilder _builder;
        private readonly ILogger<OperationsExcelReport> _logger;

        public OperationsExcelReport(IPatientRepository patientRepo, IDoctorRepository doctorRepo,
            IDiseaseRepository diseaseRepo, IPatientDiseaseRepository linkRepo, IVisitRepository visitRepo,
            ExcelBuilder builder, ILogger<OperationsExcelReport> logger)
        {
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
            _diseaseRepo = diseaseRepo;
            _linkRepo = linkRepo;
            _visitRepo = visitRepo;
            _builder = builder;
            _logger = logger;
        }

        public void Generate(DateTime from, DateTime to, string filePath)
        {
            _logger.LogInformation("Отчет Excel: период {From} – {To}, файл={File}", from.ToString("dd.MM.yyyy"), to.ToString("dd.MM.yyyy"), filePath);

            if (from.Date > to.Date)
            {
                _logger.LogWarning("Отчет Excel не сформирован: дата начала позже даты окончания");
                throw new ArgumentException("Дата начала не может быть позже даты окончания");
            }

            try
            {
                var patients = _patientRepo.ReadAll().ToList();
                var doctors = _doctorRepo.ReadAll().ToList();
                var diseases = _diseaseRepo.ReadAll().ToList();

                var links = _linkRepo.ReadAll()
                    .Where(l => l.RecordDate.Date >= from.Date && l.RecordDate.Date <= to.Date)
                    .ToList();
                var visits = _visitRepo.ReadAll()
                    .Where(v => v.VisitDate.Date >= from.Date && v.VisitDate.Date <= to.Date)
                    .ToList();

                var patientIds = links.Select(l => l.PatientId).Union(visits.Select(v => v.PatientId)).Distinct();

                // Строки объединяют две операции: колонки болезни заполняются из «Истории болезней», колонки приёма — из «Приёма»
                var rows = patientIds.SelectMany(patientId =>
                {
                    var name = patients.FirstOrDefault(p => p.Id == patientId)?.FullName ?? "?";
                    var patientLinks = links.Where(l => l.PatientId == patientId).OrderBy(l => l.RecordDate).ToList();
                    var patientVisits = visits.Where(v => v.PatientId == patientId).OrderBy(v => v.VisitDate).ToList();
                    int count = Math.Max(patientLinks.Count, patientVisits.Count);

                    return Enumerable.Range(0, count).Select(i => (IList<object>)new List<object>
                    {
                        name,
                        i < patientLinks.Count ? DiseaseName(diseases, patientLinks[i]) : "",
                        i < patientLinks.Count ? patientLinks[i].Status.ToRussian() : "",
                        i < patientLinks.Count ? patientLinks[i].RecordDate.ToString("dd.MM.yyyy") : "",
                        i < patientVisits.Count ? patientVisits[i].VisitDate.ToString("dd.MM.yyyy") : "",
                        i < patientVisits.Count ? DoctorName(doctors, patientVisits[i]) : ""
                    });
                }).ToList();

                var headers = new List<string> { "Пациент", "Болезнь", "Статус", "Дата записи", "Дата приёма", "Врач" };
                var recovered = links.Count(l => l.Status == HealthStatus.Recovered);

                _builder.AddTitle("Отчет по операциям пациентов")
                    .AddText($"Период: {from:dd.MM.yyyy} – {to:dd.MM.yyyy}")
                    .AddTable(headers, rows)
                    .AddTotalRow(new List<object>
                    {
                        "Итого",
                        links.Count,
                        $"выздоровели: {recovered}",
                        "",
                        visits.Count,
                        ""
                    });

                _builder.Save(filePath);
                _logger.LogInformation("Отчет Excel сохранен: строк={Rows}, файл={File}", rows.Count, filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчета Excel");
                throw;
            }
        }

        private static string DiseaseName(IList<Disease> diseases, PatientDisease link) =>
            diseases.FirstOrDefault(d => d.Id == link.DiseaseId)?.Name ?? "?";

        private static string DoctorName(IList<Doctor> doctors, Visit visit) =>
            doctors.FirstOrDefault(d => d.Id == visit.DoctorId)?.FullName ?? "?";
    }
}
