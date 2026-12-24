using SquaresBackend.DTO;

namespace SquaresBackend.Services;

public interface IUserService
{
    Task<AppUserDto[]> GetAllAsync(CancellationToken cancellationToken = default);

    Task<AppUserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<AppUserDto> CreateAsync(AppUserDto user, CancellationToken cancellationToken = default);

    Task<AppUserDto?> UpdateAsync(AppUserDto user, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
