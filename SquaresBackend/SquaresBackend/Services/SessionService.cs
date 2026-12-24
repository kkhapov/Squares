using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SquaresBackend.DTO;
using SquaresBackend.Entities;

namespace SquaresBackend.Services;

public sealed class SessionService : ISessionService
{
    private readonly AppDbContext _db;

    public SessionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<SessionDto[]> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var sessions = await _db.Sessions
            .AsNoTracking()
            .OrderBy(session => session.Id)
            .ToArrayAsync(cancellationToken);

        return sessions.Select(ToDto).ToArray();
    }

    public async Task<SessionDto[]> GetByGameIdAsync(
        string gameId,
        CancellationToken cancellationToken = default)
    {
        var sessions = await _db.Sessions
            .AsNoTracking()
            .Where(session => session.GameId == gameId)
            .OrderBy(session => session.Id)
            .ToArrayAsync(cancellationToken);

        return sessions.Select(ToDto).ToArray();
    }

    public async Task<SessionDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var session = await _db.Sessions
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return session is null ? null : ToDto(session);
    }

    public async Task<SessionDto> CreateAsync(
        SessionDto session,
        CancellationToken cancellationToken = default)
    {
        var entity = new Session
        {
            Id = session.Id == Guid.Empty ? Guid.NewGuid() : session.Id,
            GameId = session.GameId,
            Status = ToEntityStatus(session.Status),
            GameState = session.GameState,
        };

        _db.Sessions.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    public async Task<SessionDto?> UpdateAsync(
        SessionDto session,
        CancellationToken cancellationToken = default)
    {
        var existing = await _db.Sessions
            .FirstOrDefaultAsync(item => item.Id == session.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        existing.GameId = session.GameId;
        existing.Status = ToEntityStatus(session.Status);
        existing.GameState = session.GameState;

        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(existing);
    }

    public async Task<bool> SetStatusAsync(
        Guid id,
        SessionStatus status,
        CancellationToken cancellationToken = default)
    {
        var existing = await _db.Sessions
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.Status = ToEntityStatus(status);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> UpdateGameStateAsync(
        Guid id,
        JsonDocument gameState,
        CancellationToken cancellationToken = default)
    {
        var existing = await _db.Sessions
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.GameState = gameState;
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Sessions
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        _db.Sessions.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static SessionDto ToDto(Session session) => new()
    {
        Id = session.Id,
        GameId = session.GameId,
        Status = ToDtoStatus(session.Status),
        GameState = session.GameState,
    };

    private static SessionStatus ToDtoStatus(string status) => status switch
    {
        "waiting" => SessionStatus.Waiting,
        "in_progress" => SessionStatus.InProgress,
        "finished" => SessionStatus.Finished,
        _ => throw new InvalidOperationException($"Unknown session status '{status}'."),
    };

    private static string ToEntityStatus(SessionStatus status) => status switch
    {
        SessionStatus.Waiting => "waiting",
        SessionStatus.InProgress => "in_progress",
        SessionStatus.Finished => "finished",
        _ => throw new ArgumentOutOfRangeException(
            nameof(status),
            status,
            "Unknown session status."),
    };
}
