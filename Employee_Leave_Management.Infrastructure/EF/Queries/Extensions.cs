using Employee_Leave_Management.Application.DTOs;
using Employee_Leave_Management.Infrastructure.EF.Models;
using Employee_Leave_Management.Infrastructure.EF.Queries.Handlers.Employee;

namespace Employee_Leave_Management.Infrastructure.EF.Queries;

internal static class Extensions
{
    public static EmployeeEntityDto AsDto(this EmployeeEntityReadModel readModel)
        => new EmployeeEntityDto(
            EmpId: readModel.EmpId,
            FirstName: readModel.FirstName,
            LastName: readModel.LastName,
            Title: readModel.Title);
}
