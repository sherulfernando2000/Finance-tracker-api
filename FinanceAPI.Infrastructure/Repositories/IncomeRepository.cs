using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Infrastructure.Persistence;

namespace FinanceAPI.Infrastructure.Repositories;

public class IncomeRepository : Repository<Income>, IIncomeRepository
{
    public IncomeRepository(FinanceDbContext context) : base(context)
    {
    }
}
