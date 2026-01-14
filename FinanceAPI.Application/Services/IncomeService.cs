using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.Interfaces;
using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;

namespace FinanceAPI.Application.Services;

public class IncomeService : IIncomeService
{
    private readonly IIncomeRepository _repository;

    public IncomeService(IIncomeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<IncomeDto>> GetAllAsync()
    {
        var incomes = await _repository.GetAllAsync();
        return incomes.Select(i => new IncomeDto
        {
            Id = i.Id,
            Source = i.Source,
            Amount = i.Amount,
            Date = i.Date
        });
    }

    public async Task<IncomeDto?> GetByIdAsync(Guid id)
    {
        var income = await _repository.GetByIdAsync(id);
        if (income == null) return null;

        return new IncomeDto
        {
            Id = income.Id,
            Source = income.Source,
            Amount = income.Amount,
            Date = income.Date
        };
    }

    public async Task<IncomeDto> CreateAsync(CreateIncomeDto dto)
    {
        var income = new Income
        {
            Id = Guid.NewGuid(),
            Source = dto.Source,
            Amount = dto.Amount,
            Date = dto.Date
        };

        await _repository.AddAsync(income);

        return new IncomeDto
        {
            Id = income.Id,
            Source = income.Source,
            Amount = income.Amount,
            Date = income.Date
        };
    }

    public async Task UpdateAsync(Guid id, UpdateIncomeDto dto)
    {
        var income = await _repository.GetByIdAsync(id);
        if (income == null)
        {
            throw new KeyNotFoundException($"Income with ID {id} not found.");
        }

        income.Source = dto.Source;
        income.Amount = dto.Amount;
        income.Date = dto.Date;

        await _repository.UpdateAsync(income);
    }

    public async Task DeleteAsync(Guid id)
    {
        var income = await _repository.GetByIdAsync(id);
        if (income == null)
        {
            throw new KeyNotFoundException($"Income with ID {id} not found.");
        }
        await _repository.DeleteAsync(id);
    }
}
