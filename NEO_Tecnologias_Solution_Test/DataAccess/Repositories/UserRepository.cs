using DataAcces.Entities;
using DataAcces.Persistence.Contracts;
using DataAccess.Contracts;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        protected INEOTecnologiasDbContext _dbContext;
        protected readonly DbSet<User> _dbSet;

        public UserRepository(INEOTecnologiasDbContext dbContext)
            => (_dbContext, _dbSet)
                =
               (dbContext, dbContext.Set<User>());

        public async Task<IEnumerable<User>> FindAllAsync()
            => await _dbSet.ToListAsync();
    }
}