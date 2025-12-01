
using Employee_Leave_Management.Application.Services;
using Employee_Leave_Management.Domain.Factories.Employee;
using Employee_Leave_Management.Domain.Repositories.Employee;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management_Shared.Abstractions.Commands;

namespace Employee_Leave_Management.Application.Commands.Handlers.Leave;

public record LeaveEntities(string LeaveType, int Balance) : ICommand;

public class CreateLeaveHandler : ICommandHandler<LeaveEntities>
{
    private readonly IEmployeeRepository _repository;
    private readonly IEmployeeFactory _factory;
    private readonly IFetchEmployeeService _readService;

    public CreateLeaveHandler(IEmployeeRepository repository, IEmployeeFactory factory,
        IFetchEmployeeService readService)
    {
        _repository = repository;
        _factory = factory;
        _readService = readService;
    }

    public async Task HandleAsync(LeaveEntities command)
    {
        var leaveType = command.LeaveType;
        var balance = command.Balance;

        if (await _readService.ExistsByNameAsync(leaveType))
        {
            throw new LeaveTypeAlreadyExistsException(leaveType);
        }

        var employeeEntities = new EmployeeEntities(leaveType, balance);
        var employeeEntity = _factory.CreateWithDefaultItems(employeeEntities);

        await _repository.AddAsync(employeeEntity);
    }
}

