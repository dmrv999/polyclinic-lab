using System;
using System.Windows.Forms;
using Unity;
using Unity.Lifetime;
using PolyclinicLab.Enums;
using PolyclinicLab.Forms;
using PolyclinicLab.Models;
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

            var container = CreateContainer();
            SeedData(container);

            Application.Run(container.Resolve<MainForm>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            // Репозитории хранят данные в памяти, поэтому нужен один экземпляр на всё приложение.
            container.RegisterType<IDoctorRepository, DoctorRepository>(new ContainerControlledLifetimeManager());
            container.RegisterType<IPatientRepository, PatientRepository>(new ContainerControlledLifetimeManager());
            container.RegisterType<IDiseaseRepository, DiseaseRepository>(new ContainerControlledLifetimeManager());
            container.RegisterType<IPatientDiseaseRepository, PatientDiseaseRepository>(new ContainerControlledLifetimeManager());
            container.RegisterType<IVisitRepository, VisitRepository>(new ContainerControlledLifetimeManager());

            return container;
        }

        // Тестовые данные, чтобы выпадающие списки не были пустыми при первом запуске.
        private static void SeedData(IUnityContainer container)
        {
            var docRepo = container.Resolve<IDoctorRepository>();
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

            linkRepo.Create(PatientDisease.CreateOperation(0, pat1.Id, flu.Id, HealthStatus.InTreatment));
            linkRepo.Create(PatientDisease.CreateOperation(0, pat2.Id, ard.Id, HealthStatus.Recovered));
            linkRepo.Create(PatientDisease.CreateOperation(0, pat3.Id, hyp.Id, HealthStatus.InTreatment));

            visitRepo.Create(Visit.CreateOperation(0, pat1.Id, doc1.Id, DateTime.Today.AddDays(-3)));
            visitRepo.Create(Visit.CreateOperation(0, pat2.Id, doc1.Id, DateTime.Today.AddDays(-1)));
            visitRepo.Create(Visit.CreateOperation(0, pat3.Id, doc2.Id, DateTime.Today));
        }
    }
}
