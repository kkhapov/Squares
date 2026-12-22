using System.Text.Json;

namespace SquaresBackend.Entities;

public sealed class Session
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string GameId { get; set; } = string.Empty;

    public string Status { get; set; } = "waiting";

    public JsonDocument GameState { get; set; } = JsonDocument.Parse("{}");
}
