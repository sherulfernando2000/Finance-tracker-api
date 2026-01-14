using System.Threading.Tasks;
using FinanceAPI.Domain.Entities;

namespace FinanceAPI.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}
