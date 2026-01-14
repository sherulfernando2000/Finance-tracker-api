using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Infrastructure.Persistence;

namespace FinanceAPI.Infrastructure.Repositories;

public class SavingRepository : Repository<Saving>, ISavingRepository
{
    public SavingRepository(FinanceDbContext context) : base(context)
    {
    }
}
