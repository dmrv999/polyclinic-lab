using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Unity;
using Unity.Lifetime;
using PolyclinicLab.Enums;
using PolyclinicLab.Forms;
using PolyclinicLab.Models;
using PolyclinicLab.Reports.Builders;
using PolyclinicLab.Reports.Implementations;
using PolyclinicLab.Reports.Interfaces;
using PolyclinicLab.Repositories.Implementations;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();

            try
            {
                var container = CreateContainer();
                SeedData(container);
                Log.Information("Приложение запущено");
                Application.Run(container.Resolve<MainForm>());
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Критическая ошибка при запуске");
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            var loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog(Log.Logger));
            container.RegisterInstance<ILoggerFactory>(loggerFactory, new ContainerControlledLifetimeManager());
            container.RegisterType(typeof(ILogger<>), typeof(Logger<>), new TransientLifetimeManager());

            container.RegisterType<DataContext>(new TransientLifetimeManager());
            container.RegisterType<IDoctorRepository, DoctorRepository>(new TransientLifetimeManager());
            container.RegisterType<IPatientRepository, PatientRepository>(new TransientLifetimeManager());
            container.RegisterType<IDiseaseRepository, DiseaseRepository>(new TransientLifetimeManager());
            container.RegisterType<IPatientDiseaseRepository, PatientDiseaseRepository>(new TransientLifetimeManager());
            container.RegisterType<IVisitRepository, VisitRepository>(new TransientLifetimeManager());

            // Строители документов: каждый отчет получает свой экземпляр
            container.RegisterType<WordBuilder>(new TransientLifetimeManager());
            container.RegisterType<ExcelBuilder>(new TransientLifetimeManager());
            container.RegisterType<PdfBuilder>(new TransientLifetimeManager());

            container.RegisterType<IDirectoriesWordReport, DirectoriesWordReport>(new TransientLifetimeManager());
            container.RegisterType<IOperationsExcelReport, OperationsExcelReport>(new TransientLifetimeManager());
            container.RegisterType<IDiagramPdfReport, DiagramPdfReport>(new TransientLifetimeManager());

            return container;
        }

        // Тестовые данные добавляются только при пустой базе.
        private static void SeedData(IUnityContainer container)
        {
            var docRepo = container.Resolve<IDoctorRepository>();
            if (docRepo.ReadAll().Any()) return;

            var patRepo = container.Resolve<IPatientRepository>();
            var disRepo = container.Resolve<IDiseaseRepository>();
            var linkRepo = container.Resolve<IPatientDiseaseRepository>();
            var visitRepo = container.Resolve<IVisitRepository>();

            var doc1 = Doctor.CreateEntity(0, "Иванов Иван Иванович", 0.85);
            var doc2 = Doctor.CreateEntity(0, "Петрова Анна Сергеевна", 0.92);
            var doc3 = Doctor.CreateEntity(0, "Сидоров Петр Алексеевич", 0.70);
            docRepo.Create(doc1);
            docRepo.Create(doc2);
            docRepo.Create(doc3);

            var pat1 = Patient.CreateEntity(0, "Сергеев Сергей Сергеевич", "+7-911-111-11-11", doc1.Id, Symptoms.Fever | Symptoms.Cough);
            var pat2 = Patient.CreateEntity(0, "Кузнецова Ольга Ивановна", "+7-922-222-22-22", doc1.Id, Symptoms.Headache);
            var pat3 = Patient.CreateEntity(0, "Попов Дмитрий Андреевич", "+7-933-333-33-33", doc2.Id, Symptoms.SoreThroat | Symptoms.Weakness | Symptoms.Fever);
            patRepo.Create(pat1);
            patRepo.Create(pat2);
            patRepo.Create(pat3);

            var flu = Disease.CreateEntity(0, "Грипп");
            var ard = Disease.CreateEntity(0, "ОРВИ");
            var hyp = Disease.CreateEntity(0, "Гипертония");
            disRepo.Create(flu);
            disRepo.Create(ard);
            disRepo.Create(hyp);

            linkRepo.CreateRange(new[]
            {
                PatientDisease.CreateOperation(0, pat1.Id, flu.Id, HealthStatus.InTreatment, DateTime.Today.AddDays(-5)),
                PatientDisease.CreateOperation(0, pat2.Id, ard.Id, HealthStatus.Recovered, DateTime.Today.AddDays(-10)),
                PatientDisease.CreateOperation(0, pat3.Id, hyp.Id, HealthStatus.InTreatment, DateTime.Today.AddDays(-2))
            });

            visitRepo.Create(Visit.CreateOperation(0, pat1.Id, doc1.Id, DateTime.Today.AddDays(-3)));
            visitRepo.Create(Visit.CreateOperation(0, pat2.Id, doc1.Id, DateTime.Today.AddDays(-1)));
            visitRepo.Create(Visit.CreateOperation(0, pat3.Id, doc2.Id, DateTime.Today));
        }
    }
}
