
using Lab10_LuzCama.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserRolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserRolesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("user/{userId:guid}")]
    [Authorize(Roles = AppRoles.AdminOrUser)]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var result = await _mediator.Send(new GetRolesByUserQuery(userId));
        return Ok(result);
    }

    [HttpPost("assign")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Assign([FromBody] AssignRoleToUserCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return StatusCode(201, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("remove")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Remove([FromBody] RemoveRoleFromUserCommand command)
    {
        var removed = await _mediator.Send(command);
        if (!removed) return NotFound();
        return NoContent();
    }
}