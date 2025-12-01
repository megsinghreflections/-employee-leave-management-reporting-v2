using Employee_Leave_Management.Domain.Exceptions;

namespace Employee_Leave_Management.Domain.ValueObjects;

public record LeaveEntities
{
    public string LeaveType { get; }
    public int Balance { get; }

    public LeaveEntities(string leaveType, int balance)
    {
        if (string.IsNullOrWhiteSpace(leaveType))
        {
            throw new InvalidEmployeeDetailsException();
        }

        LeaveType = leaveType.Trim();
        Balance = balance;
    }
}
