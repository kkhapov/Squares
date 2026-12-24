using System.Text.Json;

namespace SquaresBackend.Games;

public sealed class SquaresRules : IGameRules
{
    public string GameId => "squares";

    public JsonDocument GetInitialState()
    {
        return JsonDocument.Parse("{}");
    }
}
