using DataAcces.Entities;
using DataAcces.Persistence.Contracts;
using DataAccess.Contracts;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class PriorityRepository : IPriorityRepository
    {
        protected INEOTecnologiasDbContext _dbContext;
        protected readonly DbSet<Priority> _dbSet;

        public PriorityRepository(INEOTecnologiasDbContext dbContext)
            => (_dbContext, _dbSet)
                =
               (dbContext, dbContext.Set<Priority>());

        public async Task<IEnumerable<Priority>> FindAllAsync()
            => await _dbSet.ToListAsync();
    }
}