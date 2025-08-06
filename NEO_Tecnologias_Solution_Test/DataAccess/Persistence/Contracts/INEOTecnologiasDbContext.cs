using System.Data.Entity;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace DataAcces.Persistence.Contracts
{
    public interface INEOTecnologiasDbContext : IDisposable
    {
        void DetachEntity(object entity);
        DbSet<T> Set<T>() where T : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        Database Database { get; }
    }
}