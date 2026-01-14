using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;

namespace FinanceAPI.Application.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetAllAsync();
    Task<ExpenseDto?> GetByIdAsync(Guid id);
    Task<ExpenseDto> CreateAsync(CreateExpenseDto dto);
    Task UpdateAsync(Guid id, UpdateExpenseDto dto);
    Task DeleteAsync(Guid id);
}
