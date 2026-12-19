using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class PatientDiseaseRepository : RepositoryBase<PatientDisease>, IPatientDiseaseRepository
    {
        public PatientDiseaseRepository(DataContext context, ILogger<PatientDiseaseRepository> logger)
            : base(context, logger)
        {
        }

        /// <summary>Сохраняет все связи пациента с болезнями в одной транзакции: либо все, либо ни одной.</summary>
        public void CreateRange(IEnumerable<PatientDisease> links)
        {
            var items = links.ToList();
            Logger.LogInformation("Добавление связей пациент–болезнь, количество: {Count}", items.Count);

            using var transaction = Context.Database.BeginTransaction();
            try
            {
                Context.Set<PatientDisease>().AddRange(items);
                Context.SaveChanges();
                transaction.Commit();
                Logger.LogInformation("Транзакция зафиксирована");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.LogError(ex, "Ошибка при добавлении связей, транзакция откатана");
                throw;
            }
        }
    }
}
