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
        var state = JsonSerializer.Deserialize<SquaresState>(document.RootElement, Options)
            ?? throw new JsonException("Squares state is empty.");

        Validate(state);
        return state;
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

    private static void Validate(SquaresState state)
    {
        if (state.Board.Length == 0)
        {
            throw new JsonException("Squares state must contain a board.");
        }

        var columns = state.Board[0].Length;
        if (columns == 0)
        {
            throw new JsonException("Squares board rows must not be empty.");
        }

        if (state.Board.Any(row => row.Length != columns))
        {
            throw new JsonException("Squares board must be rectangular.");
        }
    }
}
