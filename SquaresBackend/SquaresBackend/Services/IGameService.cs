using SquaresBackend.DTO;

namespace SquaresBackend.Services;

public interface IGameService
{
    Task<GameDto[]> GetAllAsync(CancellationToken cancellationToken = default);

    Task<GameDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<GameDto> CreateAsync(GameDto game, CancellationToken cancellationToken = default);

    Task<GameDto?> UpdateAsync(GameDto game, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
