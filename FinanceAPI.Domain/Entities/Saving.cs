using System;

namespace FinanceAPI.Domain.Entities;

public class Saving
{
    public Guid Id { get; set; }
    public string GoalName { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
}
