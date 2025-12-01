using Employee_Leave_Management_Shared.Abstractions.Exceptions;

namespace Employee_Leave_Management.Domain.Exceptions;

    public class InvalidEmployeeDetailsException : PublicException
    {

        public InvalidEmployeeDetailsException() : base("Employee details are invalid.")
        {
        }
    }
