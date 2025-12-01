namespace Employee_Leave_Management.Infrastructure.EF.Queries.Handlers.Employee
{
    public class EmployeeEntityDto
    {
        private Guid empId;
        private string firstName;
        private string lastName;
        private string title;

        public EmployeeEntityDto(Guid EmpId, string FirstName, string LastName, string Title)
        {
            empId = EmpId;
            firstName = FirstName;
            lastName = LastName;
            title = Title;
        }
    }
}