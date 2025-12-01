using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management_Shared.Abstractions.Domains;
using Employee_Leave_Management.Domain.ValueObjects;

namespace Employee_Leave_Management.Domain.Events.Employee;

public record EmployeeExists(EmployeeEntity sampleEntity, EmployeeEntities sampleEntityItem) : IDomainEvent;
