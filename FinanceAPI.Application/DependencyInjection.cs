using FinanceAPI.Application.Interfaces;
using FinanceAPI.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<ISavingService, SavingService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
