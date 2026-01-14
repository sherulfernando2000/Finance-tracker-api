using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;

namespace FinanceAPI.Application.Interfaces;

public interface IIncomeService
{
    Task<IEnumerable<IncomeDto>> GetAllAsync();
    Task<IncomeDto?> GetByIdAsync(Guid id);
    Task<IncomeDto> CreateAsync(CreateIncomeDto dto);
    Task UpdateAsync(Guid id, UpdateIncomeDto dto);
    Task DeleteAsync(Guid id);
}
