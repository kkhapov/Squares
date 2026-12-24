using SquaresBackend.Games.Squares;

namespace SquaresBackend.Games;

public sealed class GameRegistry : IGameRegistry
{
    public IGameRules[] GetRules()
    {
        return new IGameRules[]
        {
            new SquaresRules(),
        };
    }
}
