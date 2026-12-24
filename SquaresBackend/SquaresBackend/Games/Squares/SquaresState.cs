namespace SquaresBackend.Games.Squares;

public sealed class SquaresState
{
    // В клетках доски хранится seat игрока; пустая (белая) клетка — EmptySeat.
    public const short EmptySeat = -1;

    public short[][] Board { get; set; } = Array.Empty<short[]>();

    public short CurrentPlayer { get; set; }

    // Индекс массива — seat игрока, значение — его предложка.
    public SquaresDeckPiece[][] Decks { get; set; } = Array.Empty<SquaresDeckPiece[]>();
}
