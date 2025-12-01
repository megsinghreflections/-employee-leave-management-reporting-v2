using Employee_Leave_Management.Application.Services;
using Employee_Leave_Management.Domain.Repositories.Employee;
using Employee_Leave_Management.Infrastructure.EF.Contexts;
using Employee_Leave_Management.Infrastructure.EF.Options;
using Employee_Leave_Management.Infrastructure.EF.Repositories.Employee;
using Employee_Leave_Management.Infrastructure.EF.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Employee_Leave_Management.Infrastructure.EF;

internal static class Extensions
{
    private static T GetOptions<T>(this IConfiguration configuration, string sectionName) where T : new()
    {
        var section = configuration.GetSection(sectionName);
        var options = new T();
        section.Bind(options);
        return options;
    }

    public static IServiceCollection AddSQLDB(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IEmployeeRepository, EmployeeEntityRepository>();
        services.AddScoped<IFetchEmployeeService, EmployeeEntityReadService>();

        var options = configuration.GetOptions<DataBaseOptions>("DataBaseConnectionString");
        services.AddDbContext<ReadDbContext>(ctx =>
            ctx.UseSqlServer(options.ConnectionString));

        services.AddDbContext<WriteDbContext>(ctx =>
            ctx.UseSqlServer(options.ConnectionString));

        return services;
    }
}
