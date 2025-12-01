
namespace Employee_Leave_Management.Application.Commands.Handlers.Leave
{
    [Serializable]
    internal class LeaveTypeAlreadyExistsException : Exception
    {
        public LeaveTypeAlreadyExistsException()
        {
        }

        public LeaveTypeAlreadyExistsException(string? message) : base(message)
        {
        }

        public LeaveTypeAlreadyExistsException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}