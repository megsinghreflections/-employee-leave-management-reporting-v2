
using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management.Domain.ValueObjects;

namespace Employee_Leave_Management.Domain.Factories.Employee;

    public interface IEmployeeFactory
    {
        EmployeeEntity Create(EmployeeEntities employeeEntities);

        EmployeeEntity CreateWithDefaultItems(EmployeeEntities employeeEntities);
    }
