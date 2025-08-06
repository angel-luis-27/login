using DataAcces.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Contracts
{
    public interface IIncidentTechnicalRepository
    {
        void Add(IncidentTechnical entity);
        Task<int> CommitInIncidentTechnicalAsync();
        IEnumerable<IncidentTechnical> FindAll();
    }
}