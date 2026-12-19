using Microsoft.Extensions.Logging;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Repositories.Implementations
{
    public class VisitRepository : RepositoryBase<Visit>, IVisitRepository
    {
        public VisitRepository(DataContext context, ILogger<VisitRepository> logger) : base(context, logger)
        {
        }
    }
}
