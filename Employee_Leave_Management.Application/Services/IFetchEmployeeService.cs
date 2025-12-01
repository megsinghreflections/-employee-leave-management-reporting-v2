namespace Employee_Leave_Management.Application.Services;

public interface IFetchEmployeeService
{
    Task<bool> ExistsByNameAsync(string name);
}
