using Microsoft.AspNetCore.Mvc;
using SquaresBackend.DTO;
using SquaresBackend.Services;

namespace SquaresBackend.Controllers;

[ApiController]
[Route("session")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("{gameId}")]
    public async Task<IActionResult> StartSession(
        [FromRoute] string gameId,
        CancellationToken cancellationToken)
    {
        var session = new SessionDto
        {
            Id = Guid.NewGuid(),
            GameId = gameId,
            GameState = X.GetInitialState(),
        };

        var created = await _sessionService.CreateAsync(session, cancellationToken);
        return Created($"/session/{created.Id}", created);
    }
}
