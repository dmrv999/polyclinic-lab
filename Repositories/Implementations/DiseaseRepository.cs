using Microsoft.Extensions.Logging;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class DiseaseRepository : RepositoryBase<Disease>, IDiseaseRepository
    {
        public DiseaseRepository(DataContext context, ILogger<DiseaseRepository> logger) : base(context, logger)
        {
        }
    }
}
