using Microsoft.Extensions.Logging;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class DoctorRepository : RepositoryBase<Doctor>, IDoctorRepository
    {
        public DoctorRepository(DataContext context, ILogger<DoctorRepository> logger) : base(context, logger)
        {
        }
    }
}
