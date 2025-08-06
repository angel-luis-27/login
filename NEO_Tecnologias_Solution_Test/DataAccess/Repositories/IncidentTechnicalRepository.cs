using DataAcces.Entities;
using DataAcces.Persistence.Contracts;
using DataAccess.Contracts;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class IncidentTechnicalRepository : IIncidentTechnicalRepository
    {
        protected INEOTecnologiasDbContext _dbContext;
        protected readonly DbSet<IncidentTechnical> _dbSet;

        public IncidentTechnicalRepository(INEOTecnologiasDbContext dbContext)
            => (_dbContext, _dbSet)
                =
               (dbContext, dbContext.Set<IncidentTechnical>());

        public void Add(IncidentTechnical entity)
            => _dbSet.Add(entity);

        public IEnumerable<IncidentTechnical> FindAll()
        {
            var incidents = _dbSet
                .Include(i => i.User)
                .Include(i => i.Technical)
                .Include(i => i.Priority)
                .Include(i => i.StateIncidentTechnical)
                .ToList();

            return incidents;
        }

        public async Task<int> CommitInIncidentTechnicalAsync()
            => await _dbContext.SaveChangesAsync(CancellationToken.None);
    }
}