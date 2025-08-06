using DataAcces.Entities;
using DataAcces.Persistence.Contracts;
using DataAccess.Contracts;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class StateIncidentTechnicalRepository 
        : IStateIncidentTechnicalRepository
    {
        protected INEOTecnologiasDbContext _dbContext;
        protected readonly DbSet<StateIncidentTechnical> _dbSet;

        public StateIncidentTechnicalRepository(INEOTecnologiasDbContext dbContext)
            => (_dbContext, _dbSet) 
                = 
               (dbContext, dbContext.Set<StateIncidentTechnical>());

        public async Task<IEnumerable<StateIncidentTechnical>> FindAllAsync()
            => await _dbSet.ToListAsync();
    }
}