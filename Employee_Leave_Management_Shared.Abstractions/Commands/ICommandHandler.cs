namespace Employee_Leave_Management_Shared.Abstractions.Commands;

    public interface ICommandHandler<in TCommand> where TCommand : class, ICommand
    {
        Task HandleAsync(TCommand command);
    }
