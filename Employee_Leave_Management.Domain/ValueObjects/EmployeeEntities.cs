using Employee_Leave_Management.Domain.Exceptions;

namespace Employee_Leave_Management.Domain.ValueObjects;

    public record EmployeeEntities
    {
    private string name;
    private uint quantity;
    private string leaveType;
    private int balance;
    private Guid empId;

    public string FirstName { get; }
    public string LastName { get; } 
    public int EmpId { get; }

        public bool IsActive { get; init; }

        public EmployeeEntities(string fName, string lName, int empId, bool isActive = false)
        {
            if (string.IsNullOrWhiteSpace(fName))
            {
                throw new InvalidEmployeeDetailsException();
            }

            FirstName = fName;
            LastName = lName;
            EmpId = empId;
            IsActive = isActive;
        }

    public EmployeeEntities(Guid empId, string name, uint quantity)
    {
        this.name = name;
        this.quantity = quantity;
    }

    public EmployeeEntities(string leaveType, int balance)
    {
        this.leaveType = leaveType;
        this.balance = balance;
    }

    public EmployeeEntities(Guid empId, string firstName, string lastName)
    {
        this.empId = empId;
        FirstName = firstName;
        LastName = lastName;
    }
}
