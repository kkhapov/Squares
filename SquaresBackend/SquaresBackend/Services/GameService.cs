using Microsoft.EntityFrameworkCore;
using SquaresBackend.Entities;

namespace SquaresBackend.Services;

public sealed class GameService
{
    private readonly AppDbContext _db;

    public GameService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Game>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Games
            .AsNoTracking()
            .OrderBy(game => game.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Game?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _db.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);
    }

    public async Task<Game> CreateAsync(Game game, CancellationToken cancellationToken = default)
    {
        _db.Games.Add(game);
        await _db.SaveChangesAsync(cancellationToken);
        return game;
    }

    public async Task<Game?> UpdateAsync(Game game, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Games
            .FirstOrDefaultAsync(item => item.Id == game.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        existing.Title = game.Title;
        existing.Description = game.Description;
        existing.MinPlayers = game.MinPlayers;
        existing.MaxPlayers = game.MaxPlayers;
        existing.IsActive = game.IsActive;

        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Games
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        _db.Games.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
