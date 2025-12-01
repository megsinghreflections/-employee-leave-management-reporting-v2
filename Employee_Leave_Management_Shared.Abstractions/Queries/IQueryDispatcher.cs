namespace Employee_Leave_Management_Shared.Abstractions.Queries;

    public interface IQueryDispatcher
    {
        Task<TResult> QueryAsync<TResult>(IQuery<TResult> query);
    }
