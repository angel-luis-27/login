using DataAcces.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Contracts
{
    public interface ITechnicalRepository
    {
        Task<IEnumerable<Technical>> FindAllAsync();
    }
}