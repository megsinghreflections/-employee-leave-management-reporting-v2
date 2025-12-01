
using Employee_Leave_Management.Domain.Repositories.Employee;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management_Shared.Abstractions.Commands;

namespace Employee_Leave_Management.Application.Commands.Handlers.Leave;

internal sealed class RejectLeaveHandler : ICommandHandler<LeaveEntities>
{
    private readonly IEmployeeRepository _repository;

    public RejectLeaveHandler(IEmployeeRepository repository)
        => _repository = repository;

    public async Task HandleAsync(LeaveEntities command)
    {
        //var leaveEntities = new LeaveEntities
        //{
        //    LeaveType = command.LeaveType,
        //    Balance = command.Balance
        //};

        //var employeeEntity = await _repository.GetAsync(leaveEntities);

        //if (employeeEntity is null)
        //{
        //    throw new SampleEntityNotFound(command.LeaveType);
        //}

        //employeeEntity.RemoveItem(command.LeaveType);

       // await _repository.UpdateAsync(employeeEntity);
    }
}

