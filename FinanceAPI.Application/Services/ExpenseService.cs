using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.Interfaces;
using FinanceAPI.Domain.Entities;
using FinanceAPI.Domain.Interfaces;

namespace FinanceAPI.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repository;

    public ExpenseService(IExpenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
    {
        var expenses = await _repository.GetAllAsync();
        return expenses.Select(e => new ExpenseDto
        {
            Id = e.Id,
            Title = e.Title,
            Amount = e.Amount,
            Category = e.Category,
            Date = e.Date
        });
    }

    public async Task<ExpenseDto?> GetByIdAsync(Guid id)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense == null) return null;

        return new ExpenseDto
        {
            Id = expense.Id,
            Title = expense.Title,
            Amount = expense.Amount,
            Category = expense.Category,
            Date = expense.Date
        };
    }

    public async Task<ExpenseDto> CreateAsync(CreateExpenseDto dto)
    {
        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Amount = dto.Amount,
            Category = dto.Category,
            Date = dto.Date
        };

        await _repository.AddAsync(expense);

        return new ExpenseDto
        {
            Id = expense.Id,
            Title = expense.Title,
            Amount = expense.Amount,
            Category = expense.Category,
            Date = expense.Date
        };
    }

    public async Task UpdateAsync(Guid id, UpdateExpenseDto dto)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense == null)
        {
            throw new KeyNotFoundException($"Expense with ID {id} not found.");
        }

        expense.Title = dto.Title;
        expense.Amount = dto.Amount;
        expense.Category = dto.Category;
        expense.Date = dto.Date;

        await _repository.UpdateAsync(expense);
    }

    public async Task DeleteAsync(Guid id)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense == null)
        {
            throw new KeyNotFoundException($"Expense with ID {id} not found.");
        }
        await _repository.DeleteAsync(id);
    }
}
