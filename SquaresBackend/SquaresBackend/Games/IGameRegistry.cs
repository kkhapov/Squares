namespace SquaresBackend.Games;

public interface IGameRegistry
{
    IGameRules[] GetRules();
}
