using DataAcces.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Contracts
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> FindAllAsync();
    }
}