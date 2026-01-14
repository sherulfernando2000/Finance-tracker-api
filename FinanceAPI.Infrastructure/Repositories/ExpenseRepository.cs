using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;
using FinanceAPI.Infrastructure.Persistence;

namespace FinanceAPI.Infrastructure.Repositories;

public class ExpenseRepository : Repository<Expense>, IExpenseRepository
{
    public ExpenseRepository(FinanceDbContext context) : base(context)
    {
    }
}
