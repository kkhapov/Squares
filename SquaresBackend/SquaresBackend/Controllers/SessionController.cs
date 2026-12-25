using Microsoft.AspNetCore.Mvc;
using SquaresBackend.DTO;
using SquaresBackend.Games;
using SquaresBackend.Games.Squares;
using SquaresBackend.Services;

namespace SquaresBackend.Controllers;

[ApiController]
[Route("session")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly IGameService _gameService;
    private readonly IGameRegistry _gameRegistry;

    public SessionController(
        ISessionService sessionService,
        IGameService gameService,
        IGameRegistry gameRegistry)
    {
        _sessionService = sessionService;
        _gameService = gameService;
        _gameRegistry = gameRegistry;
    }

    [HttpPost("{gameId}")]
    [ProducesResponseType(typeof(SessionDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> StartSession(
        [FromRoute] string gameId,
        CancellationToken cancellationToken)
    {
        var rules = _gameRegistry.GetRules()
            .FirstOrDefault(item => item.GameId == gameId);
        if (rules is null)
        {
            return NotFound();
        }

        var game = await _gameService.GetByIdAsync(gameId, cancellationToken);
        if (game is null || !game.IsActive)
        {
            return NotFound();
        }

        var session = new SessionDto
        {
            Id = Guid.NewGuid(),
            GameId = gameId,
            GameState = rules.GetInitialState(),
        };

        var created = await _sessionService.CreateAsync(session, cancellationToken);
        return Created($"/session/{created.Id}", created);
    }

    [HttpPost("{sessionId:guid}/moves")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(SquaresState), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MakeMove(
        [FromRoute] Guid sessionId,
        [FromBody] SquaresMove move,
        CancellationToken cancellationToken)
    {
        var session = await _sessionService.GetByIdAsync(sessionId, cancellationToken);
        if (session is null)
        {
            return NotFound();
        }

        var rules = _gameRegistry.GetRules()
            .FirstOrDefault(item => item.GameId == session.GameId);
        if (rules is null)
        {
            return NotFound();
        }

        try
        {
            var newState = rules.ApplyMove(
                session.GameState,
                SquaresStateParser.MoveToJsonDocument(move),
                move.Seat);

            var updated = await _sessionService.UpdateGameStateAsync(
                sessionId,
                newState,
                cancellationToken);

            if (!updated)
            {
                return NotFound();
            }

            return Ok(newState);
        }
        catch (InvalidMoveException)
        {
            return BadRequest("wrong move");
        }
    }

    [HttpDelete("{sessionId:guid}")]
    public async Task<IActionResult> EndSession(
        [FromRoute] Guid sessionId,
        CancellationToken cancellationToken)
    {
        var deleted = await _sessionService.DeleteAsync(sessionId, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
