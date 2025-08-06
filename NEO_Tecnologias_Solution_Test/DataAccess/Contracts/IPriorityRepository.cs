using DataAcces.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Contracts
{
    public interface IPriorityRepository
    {
        Task<IEnumerable<Priority>> FindAllAsync();
    }
}