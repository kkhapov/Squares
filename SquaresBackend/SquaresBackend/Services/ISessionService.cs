using System.Text.Json;
using SquaresBackend.DTO;

namespace SquaresBackend.Services;

public interface ISessionService
{
    Task<SessionDto[]> GetAllAsync(CancellationToken cancellationToken = default);

    Task<SessionDto[]> GetByGameIdAsync(
        string gameId,
        CancellationToken cancellationToken = default);

    Task<SessionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SessionDto> CreateAsync(
        SessionDto session,
        CancellationToken cancellationToken = default);

    Task<SessionDto?> UpdateAsync(
        SessionDto session,
        CancellationToken cancellationToken = default);

    Task<bool> SetStatusAsync(
        Guid id,
        SessionStatus status,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateGameStateAsync(
        Guid id,
        JsonDocument gameState,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
