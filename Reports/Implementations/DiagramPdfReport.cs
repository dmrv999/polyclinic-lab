using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using PolyclinicLab.Reports.Builders;
using PolyclinicLab.Reports.Interfaces;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Reports.Implementations
{
    /// <summary>Отчет по операции «Приём» на выбранную дату: круговая диаграмма распределения приёмов по врачам.</summary>
    public class DiagramPdfReport : IDiagramPdfReport
    {
        private readonly IVisitRepository _visitRepo;
        private readonly IDoctorRepository _doctorRepo;
        private readonly PdfBuilder _builder;
        private readonly ILogger<DiagramPdfReport> _logger;

        public DiagramPdfReport(IVisitRepository visitRepo, IDoctorRepository doctorRepo,
            PdfBuilder builder, ILogger<DiagramPdfReport> logger)
        {
            _visitRepo = visitRepo;
            _doctorRepo = doctorRepo;
            _builder = builder;
            _logger = logger;
        }

        public void Generate(DateTime date, string filePath)
        {
            _logger.LogInformation("Отчет PDF: дата={Date}, файл={File}", date.ToString("dd.MM.yyyy"), filePath);

            try
            {
                var doctors = _doctorRepo.ReadAll().ToList();
                var visits = _visitRepo.ReadAll()
                    .Where(v => v.VisitDate.Date == date.Date)
                    .ToList();

                if (!visits.Any())
                {
                    _logger.LogWarning("Отчет PDF не сформирован: приёмов на {Date} нет", date.ToString("dd.MM.yyyy"));
                    throw new InvalidOperationException("На выбранную дату приёмов нет");
                }

                var distribution = visits
                    .GroupBy(v => doctors.FirstOrDefault(d => d.Id == v.DoctorId)?.FullName ?? "?")
                    .ToDictionary(g => g.Key, g => (double)g.Count());

                _builder.AddHeading("Распределение приёмов по врачам")
                    .AddText($"Дата: {date:dd.MM.yyyy}, всего приёмов: {visits.Count}")
                    .AddPieChart(distribution)
                    .Save(filePath);

                _logger.LogInformation("Отчет PDF сохранен: приёмов={Count}, файл={File}", visits.Count, filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчета PDF");
                throw;
            }
        }
    }
}
