
namespace Employee_Leave_Management.Application.Commands.Handlers.Employee
{
    [Serializable]
    internal class EmployeeNotFound : Exception
    {
        public EmployeeNotFound()
        {
        }

        public EmployeeNotFound(string? message) : base(message)
        {
        }

        public EmployeeNotFound(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}