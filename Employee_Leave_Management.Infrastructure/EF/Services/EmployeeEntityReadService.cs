using Employee_Leave_Management.Application.Services;
using Employee_Leave_Management.Infrastructure.EF.Contexts;
using Employee_Leave_Management.Infrastructure.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Leave_Management.Infrastructure.EF.Services;

internal sealed class EmployeeEntityReadService : IFetchEmployeeService
{
    private readonly DbSet<EmployeeEntityReadModel> _sampleEntity;

    public EmployeeEntityReadService(ReadDbContext context)
        => _sampleEntity = context.SampleEntities;

    public Task<bool> ExistsByNameAsync(string name)
        => _sampleEntity.AnyAsync(pl => pl.FirstName == name);
}
