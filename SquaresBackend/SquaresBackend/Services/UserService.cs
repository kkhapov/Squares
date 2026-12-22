using Microsoft.EntityFrameworkCore;
using SquaresBackend.Entities;

namespace SquaresBackend.Services;

public sealed class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<AppUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public async Task<AppUser> CreateAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<AppUser?> UpdateAsync(AppUser user, CancellationToken cancellationToken = default)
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
        return existing;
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
}
