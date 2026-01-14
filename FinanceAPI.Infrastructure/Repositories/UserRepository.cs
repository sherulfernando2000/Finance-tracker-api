using System.Threading.Tasks;
using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceAPI.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    private readonly FinanceDbContext _context;

    public UserRepository(FinanceDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}
