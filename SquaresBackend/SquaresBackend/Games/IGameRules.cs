using System.Text.Json;

namespace SquaresBackend.Games;

public interface IGameRules
{
    string GameId { get; }

    JsonDocument GetInitialState();

    JsonDocument ApplyMove(JsonDocument state, JsonDocument move, short seat);
}
