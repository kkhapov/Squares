using Microsoft.EntityFrameworkCore;
using SquaresBackend.DTO;
using SquaresBackend.Entities;

namespace SquaresBackend.Services;

public sealed class GameService : IGameService
{
    private readonly AppDbContext _db;

    public GameService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<GameDto[]> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var games = await _db.GameMetaInfos
            .AsNoTracking()
            .OrderBy(game => game.Id)
            .ToArrayAsync(cancellationToken);

        return games.Select(ToDto).ToArray();
    }

    public async Task<GameDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var game = await _db.GameMetaInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return game is null ? null : ToDto(game);
    }

    public async Task<GameDto> CreateAsync(GameDto game, CancellationToken cancellationToken = default)
    {
        var entity = new GameMetaInfo
        {
            Id = game.Id,
            Title = game.Title,
            Description = game.Description,
            MinPlayers = game.MinPlayers,
            MaxPlayers = game.MaxPlayers,
            IsActive = game.IsActive,
        };

        _db.GameMetaInfos.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    public async Task<GameDto?> UpdateAsync(GameDto game, CancellationToken cancellationToken = default)
    {
        var existing = await _db.GameMetaInfos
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
        return ToDto(existing);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.GameMetaInfos
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        _db.GameMetaInfos.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static GameDto ToDto(GameMetaInfo game) => new()
    {
        Id = game.Id,
        Title = game.Title,
        Description = game.Description,
        MinPlayers = game.MinPlayers,
        MaxPlayers = game.MaxPlayers,
        IsActive = game.IsActive,
    };
}
