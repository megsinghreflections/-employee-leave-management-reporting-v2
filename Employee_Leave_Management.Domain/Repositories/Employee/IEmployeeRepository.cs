using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management.Domain.ValueObjects;

namespace Employee_Leave_Management.Domain.Repositories.Employee;

    public interface IEmployeeRepository
    {
        Task<EmployeeEntity> GetAsync(EmployeeEntities employeeEntities);
        Task AddAsync(EmployeeEntity employeeEntity);
        Task UpdateAsync(EmployeeEntity employeeEntity);
        Task DeleteAsync(EmployeeEntity employeeEntity);
    }
