using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;

namespace FinanceAPI.Application.Interfaces;

public interface ISavingService
{
    Task<IEnumerable<SavingDto>> GetAllAsync();
    Task<SavingDto?> GetByIdAsync(Guid id);
    Task<SavingDto> CreateAsync(CreateSavingDto dto);
    Task UpdateAsync(Guid id, UpdateSavingDto dto);
    Task DeleteAsync(Guid id);
}
