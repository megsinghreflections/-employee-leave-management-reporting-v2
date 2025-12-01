using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management.Domain.Repositories.Employee;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management.Infrastructure.EF.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Employee_Leave_Management.Infrastructure.EF.Repositories.Employee;

internal sealed class EmployeeEntityRepository : IEmployeeRepository
{
    private readonly DbSet<EmployeeEntity> _employeeEntities;
    private readonly WriteDbContext _writeDbContext;

    public EmployeeEntityRepository(WriteDbContext writeDbContext)
    {
        //_employeeEntities = writeDbContext.EmployeeEntities;
        _writeDbContext = writeDbContext;
    }

    public Task AddAsync(EmployeeEntity employeeEntity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(EmployeeEntity employeeEntity)
    {
        throw new NotImplementedException();
    }

    public Task<EmployeeEntity> GetAsync(EmployeeEntities employeeEntities)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(EmployeeEntity employeeEntity)
    {
        throw new NotImplementedException();
    }
}

