using Employee_Leave_Management.Application.Commands.Queries;
using Employee_Leave_Management.Domain.Repositories.Employee;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management_Shared.Abstractions.Commands;

namespace Employee_Leave_Management.Application.Commands.Handlers.Employee;

internal sealed class AddEmployeeHandler : ICommandHandler<AddEmployee>
{
    private readonly IEmployeeRepository _repository;

    public AddEmployeeHandler(IEmployeeRepository repository)
        => _repository = repository;

    public async Task HandleAsync(AddEmployee command)
    {
        var employeeEntities = new EmployeeEntities(command.EmpId, command.FirstName, command.LastName);
        var employee = await _repository.GetAsync(employeeEntities);

        if (employee is null)
        {
            throw new EmployeeNotFound(command.FirstName);
        }

        var employeeItem = new EmployeeEntities(command.EmpId, command.FirstName, command.LastName);
        employee.AddItem(employeeItem);

        await _repository.UpdateAsync(employee);
    }
}

