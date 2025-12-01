using Employee_Leave_Management.Application.Commands.Queries;
using Employee_Leave_Management.Application.DTOs;
using Employee_Leave_Management.Infrastructure.EF.Queries.Handlers.Employee;
using Employee_Leave_Management_Shared.Abstractions.Commands;
using Employee_Leave_Management_Shared.Abstractions.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Leave_Management.Api.Controllers;

public class EmployeeController : BaseController
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;

    public EmployeeController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeEntityDto>>> Get([FromQuery] SearchEmployee query)
    {
        var result = await _queryDispatcher.QueryAsync(query);
        return OkOrNotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AddEmployee command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return CreatedAtAction(nameof(Get), new { id = command.EmpId }, null);
    }

    [HttpPut("{EmpId}/items")]
    public async Task<IActionResult> Put([FromBody] AddEmployee command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }

    [HttpPut("{SampleEntityId:guid}/items/{name}/SearchEmployee")]
    public async Task<IActionResult> Put([FromBody] SearchEmployee command)
    {
        var result = await _queryDispatcher.QueryAsync(command);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromBody] RemoveEmployee command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }
}
