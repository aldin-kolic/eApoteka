using Market.Application.Modules.Users.Commands.Create;
using Market.Application.Modules.Users.Commands.Disable;
using Market.Application.Modules.Users.Commands.Enable;
using Market.Application.Modules.Users.Commands.Update;
using Market.Application.Modules.Users.Queries.GetById;
using Market.Application.Modules.Users.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class UsersController (ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListUsersQueryDto>> List([FromQuery] ListUsersQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<GetUserByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var query = new GetUserByIdQuery { Id = id };
        var result = await sender.Send(query, ct);
        return result;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateUserCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        await sender.Send(new DisableUserCommand { Id = id }, ct);
        return NoContent();
    }

    [HttpPut("{id:int}/enable")]
    public async Task<IActionResult> Enable(int id, CancellationToken ct)
    {
        await sender.Send(new EnableUserCommand { Id = id }, ct);
        return NoContent();
    }
}