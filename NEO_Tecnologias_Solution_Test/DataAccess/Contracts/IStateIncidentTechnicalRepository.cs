using DataAcces.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Contracts
{
    public interface IStateIncidentTechnicalRepository
    {
        Task<IEnumerable<StateIncidentTechnical>> FindAllAsync();
    }
}