using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.Interfaces;
using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;

namespace FinanceAPI.Application.Services;

public class SavingService : ISavingService
{
    private readonly ISavingRepository _repository;

    public SavingService(ISavingRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SavingDto>> GetAllAsync()
    {
        var savings = await _repository.GetAllAsync();
        return savings.Select(s => new SavingDto
        {
            Id = s.Id,
            GoalName = s.GoalName,
            TargetAmount = s.TargetAmount,
            CurrentAmount = s.CurrentAmount
        });
    }

    public async Task<SavingDto?> GetByIdAsync(Guid id)
    {
        var saving = await _repository.GetByIdAsync(id);
        if (saving == null) return null;

        return new SavingDto
        {
            Id = saving.Id,
            GoalName = saving.GoalName,
            TargetAmount = saving.TargetAmount,
            CurrentAmount = saving.CurrentAmount
        };
    }

    public async Task<SavingDto> CreateAsync(CreateSavingDto dto)
    {
        var saving = new Saving
        {
            Id = Guid.NewGuid(),
            GoalName = dto.GoalName,
            TargetAmount = dto.TargetAmount,
            CurrentAmount = dto.CurrentAmount
        };

        await _repository.AddAsync(saving);

        return new SavingDto
        {
            Id = saving.Id,
            GoalName = saving.GoalName,
            TargetAmount = saving.TargetAmount,
            CurrentAmount = saving.CurrentAmount
        };
    }

    public async Task UpdateAsync(Guid id, UpdateSavingDto dto)
    {
        var saving = await _repository.GetByIdAsync(id);
        if (saving == null)
        {
            throw new KeyNotFoundException($"Saving with ID {id} not found.");
        }

        saving.GoalName = dto.GoalName;
        saving.TargetAmount = dto.TargetAmount;
        saving.CurrentAmount = dto.CurrentAmount;

        await _repository.UpdateAsync(saving);
    }

    public async Task DeleteAsync(Guid id)
    {
        var saving = await _repository.GetByIdAsync(id);
        if (saving == null)
        {
            throw new KeyNotFoundException($"Saving with ID {id} not found.");
        }
        await _repository.DeleteAsync(id);
    }
}
