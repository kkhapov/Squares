namespace SquaresBackend.Games.Squares;

public sealed class SquaresMove
{
    public required short Seat { get; set; }

    public required short X { get; set; }

    public required short Y { get; set; }

    public required short Height { get; set; }

    public required short Width { get; set; }
}
