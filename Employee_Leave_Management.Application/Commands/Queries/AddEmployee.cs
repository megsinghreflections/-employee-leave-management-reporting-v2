using Employee_Leave_Management_Shared.Abstractions.Commands;

namespace Employee_Leave_Management.Application.Commands.Queries;

public record AddEmployee(Guid EmpId, string FirstName, string LastName) : ICommand;
