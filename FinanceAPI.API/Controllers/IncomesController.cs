using System;
using System.Threading.Tasks;
using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncomesController : ControllerBase
{
    private readonly IIncomeService _service;

    public IncomesController(IIncomeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var incomes = await _service.GetAllAsync();
        return Ok(incomes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var income = await _service.GetByIdAsync(id);
        if (income == null)
            return NotFound();
        
        return Ok(income);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIncomeDto dto)
    {
        if (dto == null) return BadRequest();

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIncomeDto dto)
    {
        if (dto == null) return BadRequest();

        try
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
