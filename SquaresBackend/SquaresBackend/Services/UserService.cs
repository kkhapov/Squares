using Microsoft.EntityFrameworkCore;
using SquaresBackend.DTO;
using SquaresBackend.Entities;

namespace SquaresBackend.Services;

public sealed class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AppUserDto[]> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _db.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .ToArrayAsync(cancellationToken);

        return users.Select(ToDto).ToArray();
    }

    public async Task<AppUserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return user is null ? null : ToDto(user);
    }

    public async Task<AppUserDto> CreateAsync(AppUserDto user, CancellationToken cancellationToken = default)
    {
        var entity = new AppUser
        {
            Id = user.Id == Guid.Empty ? Guid.NewGuid() : user.Id,
            DisplayName = user.DisplayName,
            IsGuest = user.IsGuest,
        };

        _db.Users.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    public async Task<AppUserDto?> UpdateAsync(AppUserDto user, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Users
            .FirstOrDefaultAsync(item => item.Id == user.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        existing.DisplayName = user.DisplayName;
        existing.IsGuest = user.IsGuest;

        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(existing);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Users
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        _db.Users.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static AppUserDto ToDto(AppUser user) => new()
    {
        Id = user.Id,
        DisplayName = user.DisplayName,
        IsGuest = user.IsGuest,
    };
}
