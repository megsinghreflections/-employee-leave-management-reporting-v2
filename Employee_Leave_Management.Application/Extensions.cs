using Employee_Leave_Management.Domain.Factories.Employee;
using Employee_Leave_Management_Shared.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureCQRS.Application;

public static class Extensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddCommands();
        services.AddSingleton<IEmployeeFactory, EmployeeFactory>();

        return services;
    }
}
