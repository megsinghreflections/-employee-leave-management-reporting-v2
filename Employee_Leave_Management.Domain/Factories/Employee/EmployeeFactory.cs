
using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management.Domain.ValueObjects;

namespace Employee_Leave_Management.Domain.Factories.Employee;

public sealed class EmployeeFactory : IEmployeeFactory
{
    EmployeeEntity IEmployeeFactory.Create(EmployeeEntities employeeEntities)
    {
        throw new NotImplementedException();
    }

    EmployeeEntity IEmployeeFactory.CreateWithDefaultItems(EmployeeEntities employeeEntities)
    {
        throw new NotImplementedException();
    }
}
