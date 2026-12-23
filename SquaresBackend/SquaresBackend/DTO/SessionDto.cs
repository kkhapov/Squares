using System.Text.Json;

namespace SquaresBackend.DTO;

public sealed class SessionDto
{
    public Guid Id { get; set; }

    public string GameId { get; set; } = string.Empty;

    public string Status { get; set; } = "waiting";

    public JsonDocument GameState { get; set; } = JsonDocument.Parse("{}");
}
