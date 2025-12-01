using Employee_Leave_Management_Shared.Abstractions.Exceptions;

namespace Employee_Leave_Management.Domain.Exceptions;

    public class DuplicateEmployeeException : PublicException
    {
        public string FirstName { get; }
        public string LastName { get; }

        public DuplicateEmployeeException(string firstName, string lastName)
            : base($"Employee with First Name: '{firstName}' and Last Name: '{lastName}' already exists.")
        {
            FirstName = firstName;
            LastName = lastName;
        }
    }
