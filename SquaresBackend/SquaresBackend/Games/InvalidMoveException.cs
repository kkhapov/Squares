namespace SquaresBackend.Games;

public sealed class InvalidMoveException : Exception
{
    public InvalidMoveException(string message) : base(message)
    {
    }
}
