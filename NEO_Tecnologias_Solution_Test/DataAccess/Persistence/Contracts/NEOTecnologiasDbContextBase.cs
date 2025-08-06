using System.Data.Entity;

namespace DataAcces.Persistence.Contracts
{
    public abstract class NEOTecnologiasDbContextBase : DbContext, INEOTecnologiasDbContext
    {
        public NEOTecnologiasDbContextBase(string connectionString)
            : base(connectionString)
        {
        }

        public void DetachEntity(object entity)
            => Entry(entity).State = EntityState.Detached;
    }
}