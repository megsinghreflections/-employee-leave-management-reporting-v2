
using Employee_Leave_Management.Infrastructure.EF.Contexts;
using Employee_Leave_Management.Infrastructure.EF.Models;
using Employee_Leave_Management_Shared.Abstractions.Queries;
using Microsoft.EntityFrameworkCore;

namespace Employee_Leave_Management.Infrastructure.EF.Queries.Handlers.Employee;

public sealed class SearchEmployee : IQuery<IEnumerable<EmployeeEntityDto>>
{
    public string? SearchPhrase { get; set; }
}

internal sealed class SearchEmployeeHandler : IQueryHandler<SearchEmployee, IEnumerable<EmployeeEntityDto>>
{
    private readonly DbSet<EmployeeEntityReadModel> _EmployeeEntities;

    public SearchEmployeeHandler(ReadDbContext context)
        => _EmployeeEntities = context.EmployeeEntities;        

    public async Task<IEnumerable<EmployeeEntityDto>> HandleAsync(SearchEmployee query)
    {
        var dbQuery = _EmployeeEntities
            .AsQueryable();

        if (query.SearchPhrase is not null)
        {
            dbQuery = dbQuery.Where(pl =>
                Microsoft.EntityFrameworkCore.EF.Functions.Like(pl.FirstName, $"%{query.SearchPhrase}%") ||
                Microsoft.EntityFrameworkCore.EF.Functions.Like(pl.LastName, $"%{query.SearchPhrase}%") ||
                Microsoft.EntityFrameworkCore.EF.Functions.Like(pl.Title, $"%{query.SearchPhrase}%"));
        }

        return await dbQuery
            .Select(pl => pl.AsDto())
            .AsNoTracking()
            .ToListAsync();
    }
}

