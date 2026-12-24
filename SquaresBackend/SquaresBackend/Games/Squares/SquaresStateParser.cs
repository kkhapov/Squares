using System.Text.Json;

namespace SquaresBackend.Games.Squares;

public static class SquaresStateParser
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public static SquaresState FromJsonDocument(JsonDocument document)
    {
        var json = JsonSerializer.Deserialize<SquaresStateJson>(document.RootElement, Options)
            ?? throw new JsonException("Squares state is empty.");

        return ToState(json);
    }

    public static JsonDocument ToJsonDocument(SquaresState state)
    {
        var json = new SquaresStateJson
        {
            Rows = state.Board.Length,
            Columns = state.Board.Length == 0 ? 0 : state.Board[0].Length,
            Board = ExtractBoardPieces(state.Board),
            CurrentPlayer = state.CurrentPlayer,
            Decks = state.Decks,
        };

        return JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(json, Options));
    }

    public static SquaresMove MoveFromJsonDocument(JsonDocument document)
    {
        return JsonSerializer.Deserialize<SquaresMove>(document.RootElement, Options)
            ?? throw new JsonException("Squares move is empty.");
    }

    public static JsonDocument MoveToJsonDocument(SquaresMove move)
    {
        return JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(move, Options));
    }

    private static SquaresBoardPiece[] ExtractBoardPieces(short[][] board)
    {
        var pieces = new List<SquaresBoardPiece>();
        var visited = new bool[board.Length][];
        for (var row = 0; row < board.Length; row++)
        {
            visited[row] = new bool[board[row].Length];
        }

        for (var y = 0; y < board.Length; y++)
        {
            for (var x = 0; x < board[y].Length; x++)
            {
                if (visited[y][x] || board[y][x] == SquaresState.EmptySeat)
                {
                    continue;
                }

                var seat = board[y][x];

                var width = 0;
                while (x + width < board[y].Length
                    && !visited[y][x + width]
                    && board[y][x + width] == seat)
                {
                    width++;
                }

                var height = 1;
                while (y + height < board.Length
                    && RowMatches(board[y + height], visited[y + height], x, width, seat))
                {
                    height++;
                }

                for (var row = y; row < y + height; row++)
                {
                    for (var column = x; column < x + width; column++)
                    {
                        visited[row][column] = true;
                    }
                }

                pieces.Add(new SquaresBoardPiece
                {
                    X = (short)x,
                    Y = (short)y,
                    Width = (short)width,
                    Height = (short)height,
                    Seat = seat,
                });
            }
        }

        return pieces.ToArray();
    }

    private static bool RowMatches(
        short[] row,
        bool[] visitedRow,
        int x,
        int width,
        short seat)
    {
        for (var column = x; column < x + width; column++)
        {
            if (visitedRow[column] || row[column] != seat)
            {
                return false;
            }
        }

        return true;
    }

    private static SquaresState ToState(SquaresStateJson json)
    {
        if (json.Rows <= 0 || json.Columns <= 0)
        {
            throw new JsonException("Squares state must contain positive rows and columns.");
        }

        var board = new short[json.Rows][];
        for (var row = 0; row < json.Rows; row++)
        {
            board[row] = new short[json.Columns];
            Array.Fill(board[row], SquaresState.EmptySeat);
        }

        foreach (var piece in json.Board)
        {
            if (piece.Width <= 0
                || piece.Height <= 0
                || piece.X < 0
                || piece.Y < 0
                || piece.X + piece.Width > json.Columns
                || piece.Y + piece.Height > json.Rows)
            {
                throw new JsonException("Squares board piece is out of board bounds.");
            }

            for (var row = piece.Y; row < piece.Y + piece.Height; row++)
            {
                for (var column = piece.X; column < piece.X + piece.Width; column++)
                {
                    if (board[row][column] != SquaresState.EmptySeat)
                    {
                        throw new JsonException("Squares board pieces overlap.");
                    }

                    board[row][column] = piece.Seat;
                }
            }
        }

        return new SquaresState
        {
            Board = board,
            CurrentPlayer = json.CurrentPlayer,
            Decks = json.Decks,
        };
    }
}

internal sealed class SquaresStateJson
{
    public int Rows { get; set; }

    public int Columns { get; set; }

    public SquaresBoardPiece[] Board { get; set; } = Array.Empty<SquaresBoardPiece>();

    public short CurrentPlayer { get; set; }

    public SquaresDeckPiece[][] Decks { get; set; } = Array.Empty<SquaresDeckPiece[]>();
}
