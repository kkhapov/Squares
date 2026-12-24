using System.Text.Json;

namespace SquaresBackend.Games.Squares;

public sealed class SquaresRules : IGameRules
{
    public string GameId => "squares";

    public JsonDocument GetInitialState()
    {
        return JsonDocument.Parse("{}");
    }

    public JsonDocument ApplyMove(JsonDocument state, JsonDocument move, short seat)
    {
        return JsonDocument.Parse("{}");
    }
}
