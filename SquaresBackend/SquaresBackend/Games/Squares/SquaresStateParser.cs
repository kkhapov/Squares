using System.Text.Json;

namespace SquaresBackend.Games.Squares;

public static class SquaresStateParser
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public static SquaresState FromJsonDocument(JsonDocument document)
    {
        return JsonSerializer.Deserialize<SquaresState>(document.RootElement, Options)
            ?? throw new JsonException("Squares state is empty.");
    }

    public static JsonDocument ToJsonDocument(SquaresState state)
    {
        return JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(state, Options));
    }

    public static SquaresMove MoveFromJsonDocument(JsonDocument document)
    {
        return JsonSerializer.Deserialize<SquaresMove>(document.RootElement, Options)
            ?? throw new JsonException("Squares move is empty.");
    }

    public static JsonDocument MoveToJsonDocument(SquaresMove move)
    {
        return JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(move, Options));
    }
}
