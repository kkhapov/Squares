using System.Text.Json;

namespace SquaresBackend.Games.Squares;

public sealed class SquaresRules : IGameRules
{
    private const short BoardSize = 10;
    private const int DeckSize = 3;
    private const short SeatsCount = 2;

    public string GameId => "squares";

    public JsonDocument GetInitialState()
    {
        var state = new SquaresState
        {
            Board = CreateEmptyBoard(BoardSize),
            CurrentPlayer = 0,
            Decks =
            [
                CreateDeck(0),
                CreateDeck(1),
            ],
            Scores = new Dictionary<short, int>
            {
                [0] = 0,
                [1] = 0,
            },
        };

        return SquaresStateParser.ToJsonDocument(state);
    }

    public JsonDocument ApplyMove(JsonDocument state, JsonDocument move, short seat)
    {
        var gameState = SquaresStateParser.FromJsonDocument(state);
        var gameMove = SquaresStateParser.MoveFromJsonDocument(move);

        if (seat < 0 || seat >= SeatsCount)
        {
            throw new InvalidMoveException("Invalid seat.");
        }

        if (gameMove.Seat != seat)
        {
            throw new InvalidMoveException("Move seat does not match the player.");
        }

        if (gameState.CurrentPlayer != seat)
        {
            throw new InvalidMoveException("It is not this player's turn.");
        }

        if (gameState.Decks.Length <= seat || gameState.Decks[seat] is null)
        {
            throw new InvalidMoveException("Player has no deck.");
        }

        var board = gameState.Board;
        var rows = board.Length;
        var columns = board[0].Length;

        if (gameMove.Width <= 0
            || gameMove.Height <= 0
            || gameMove.X < 0
            || gameMove.Y < 0
            || gameMove.X + gameMove.Width > columns
            || gameMove.Y + gameMove.Height > rows)
        {
            throw new InvalidMoveException("Move is out of board bounds.");
        }

        var deck = gameState.Decks[seat];
        var deckIndex = Array.FindIndex(
            deck,
            piece => piece.Height == gameMove.Height && piece.Width == gameMove.Width);

        if (deckIndex < 0)
        {
            throw new InvalidMoveException("Piece is not in the player's deck.");
        }

        for (var row = gameMove.Y; row < gameMove.Y + gameMove.Height; row++)
        {
            for (var column = gameMove.X; column < gameMove.X + gameMove.Width; column++)
            {
                var currentSeat = board[row][column];
                if (currentSeat != SquaresState.EmptySeat && currentSeat != seat)
                {
                    throw new InvalidMoveException("Move paints over another player's cells.");
                }
            }
        }

        var hasOwnCells = HasSeat(board, seat);
        if (!hasOwnCells)
        {
            if (!CoversCorner(gameMove, seat, rows, columns))
            {
                throw new InvalidMoveException("First move must cover the player's corner.");
            }
        }
        else if (!HasAdjacentOwnCell(board, gameMove, seat))
        {
            throw new InvalidMoveException("Move must touch the player's cells.");
        }

        for (var row = gameMove.Y; row < gameMove.Y + gameMove.Height; row++)
        {
            for (var column = gameMove.X; column < gameMove.X + gameMove.Width; column++)
            {
                board[row][column] = seat;
            }
        }

        gameState.Scores = CalculateScores(board);
        deck[deckIndex] = CreatePiece(seat);
        gameState.CurrentPlayer = (short)(1 - seat);

        return SquaresStateParser.ToJsonDocument(gameState);
    }

    private static short[][] CreateEmptyBoard(int size)
    {
        return Enumerable.Range(0, size)
            .Select(_ => Enumerable.Repeat(SquaresState.EmptySeat, size).ToArray())
            .ToArray();
    }

    private static SquaresDeckPiece[] CreateDeck(short seat)
    {
        return Enumerable.Range(0, DeckSize)
            .Select(_ => CreatePiece(seat))
            .ToArray();
    }

    private static SquaresDeckPiece CreatePiece(short seat)
    {
        return new SquaresDeckPiece
        {
            Height = (short)Random.Shared.Next(1, 5),
            Width = (short)Random.Shared.Next(1, 5),
            Seat = seat,
        };
    }

    private static bool HasSeat(short[][] board, short seat)
    {
        return board.Any(row => row.Any(cell => cell == seat));
    }

    private static bool CoversCorner(
        SquaresMove move,
        short seat,
        int rows,
        int columns)
    {
        var cornerX = seat == 0 ? 0 : columns - 1;
        var cornerY = seat == 0 ? 0 : rows - 1;

        return move.X <= cornerX
            && cornerX < move.X + move.Width
            && move.Y <= cornerY
            && cornerY < move.Y + move.Height;
    }

    private static bool HasAdjacentOwnCell(short[][] board, SquaresMove move, short seat)
    {
        for (var row = move.Y; row < move.Y + move.Height; row++)
        {
            for (var column = move.X; column < move.X + move.Width; column++)
            {
                if (IsSeat(board, row - 1, column, seat)
                    || IsSeat(board, row + 1, column, seat)
                    || IsSeat(board, row, column - 1, seat)
                    || IsSeat(board, row, column + 1, seat))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsSeat(short[][] board, int row, int column, short seat)
    {
        return row >= 0
            && row < board.Length
            && column >= 0
            && column < board[row].Length
            && board[row][column] == seat;
    }

    private static Dictionary<short, int> CalculateScores(short[][] board)
    {
        var scores = new Dictionary<short, int>();

        for (short seat = 0; seat < SeatsCount; seat++)
        {
            scores[seat] = 0;
        }

        foreach (var row in board)
        {
            foreach (var cell in row)
            {
                if (cell != SquaresState.EmptySeat)
                {
                    scores[cell] = scores.GetValueOrDefault(cell) + 1;
                }
            }
        }

        return scores;
    }
}
