using Employee_Leave_Management.Application.Commands.Queries;
using Employee_Leave_Management.Domain.Repositories.Employee;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management_Shared.Abstractions.Commands;

namespace Employee_Leave_Management.Application.Commands.Handlers.Employee;

internal sealed class RemoveEmployeeHandler : ICommandHandler<RemoveEmployee>
{
    private readonly IEmployeeRepository _repository;

    public RemoveEmployeeHandler(IEmployeeRepository repository)
        => _repository = repository;

    public async Task HandleAsync(RemoveEmployee command)
    {
        //var employeeEntityId = new EmployeeEntities(command.Id);
        //var sampleEntity = await _repository.GetAsync(employeeEntityId);

        //if (sampleEntity is null)
        //{
        //    throw new SampleEntityNotFound(command.Id);
        //}

        //await _repository.DeleteAsync(sampleEntity);
    }
}