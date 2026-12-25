namespace SquaresBackend.Games.Squares;

public sealed class SquaresState
{
    public const short EmptySeat = -1;

    public required short[][] Board { get; set; }

    public required short CurrentPlayer { get; set; }

    public required SquaresDeckPiece[][] Decks { get; set; }

    public Dictionary<short, int> Scores { get; set; } = new();
}
