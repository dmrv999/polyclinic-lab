using Microsoft.Extensions.Logging;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class PatientRepository : RepositoryBase<Patient>, IPatientRepository
    {
        public PatientRepository(DataContext context, ILogger<PatientRepository> logger) : base(context, logger)
        {
        }
    }
}
