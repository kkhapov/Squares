using System.Text.Json;

namespace SquaresBackend.DTO;

public sealed class SessionDto
{
    public Guid Id { get; set; }

    public string GameId { get; set; } = string.Empty;

    public SessionStatus Status { get; set; } = SessionStatus.Waiting;

    public JsonDocument GameState { get; set; } = JsonDocument.Parse("{}");
}
