namespace Employee_Leave_Management.Infrastructure.EF.Models;

internal class EmployeeEntityReadModel
{
    public Guid EmpId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; } 
    public string Title { get; set; }  
}
