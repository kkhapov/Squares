using System.Text.Json;
using FluentAssertions;
using SquaresBackend.Games.Squares;

namespace SquaresBackend.Tests;

public class SquaresStateParserTests
{
    [Fact(DisplayName = "Serializes an empty board with board size, current player and decks.")]
    public void ToJsonDocument_ShouldSerializeEmptyBoardAndDecks()
    {
        var state = new SquaresState
        {
            Board = EmptyBoard(2, 3),
            CurrentPlayer = 0,
            Decks =
            [
                [new SquaresDeckPiece { Height = 1, Width = 2, Seat = 0 }],
                [new SquaresDeckPiece { Height = 2, Width = 1, Seat = 1 }],
            ],
        };

        using var document = SquaresStateParser.ToJsonDocument(state);
        var root = document.RootElement;

        root.GetProperty("rows").GetInt32().Should().Be(2);
        root.GetProperty("columns").GetInt32().Should().Be(3);
        root.GetProperty("board").ValueKind.Should().Be(JsonValueKind.Array);
        root.GetProperty("board").GetArrayLength().Should().Be(0);
        root.GetProperty("currentPlayer").GetInt32().Should().Be(0);
        root.GetProperty("decks").GetArrayLength().Should().Be(2);
    }

    [Fact(DisplayName = "Converts colored board cells into a list of rectangles.")]
    public void ToJsonDocument_ShouldConvertColoredCellsToBoardPieces()
    {
        var state = new SquaresState
        {
            Board =
            [
                [0, 0, -1, -1, -1],
                [0, 0, -1, -1, -1],
                [-1, -1, 1, 1, 1],
                [-1, -1, -1, -1, -1],
            ],
            CurrentPlayer = 1,
            Decks = [],
        };

        using var document = SquaresStateParser.ToJsonDocument(state);
        var pieces = document.RootElement.GetProperty("board").EnumerateArray().ToArray();

        pieces.Should().HaveCount(2);

        pieces[0].GetProperty("x").GetInt32().Should().Be(0);
        pieces[0].GetProperty("y").GetInt32().Should().Be(0);
        pieces[0].GetProperty("width").GetInt32().Should().Be(2);
        pieces[0].GetProperty("height").GetInt32().Should().Be(2);
        pieces[0].GetProperty("seat").GetInt32().Should().Be(0);

        pieces[1].GetProperty("x").GetInt32().Should().Be(2);
        pieces[1].GetProperty("y").GetInt32().Should().Be(2);
        pieces[1].GetProperty("width").GetInt32().Should().Be(3);
        pieces[1].GetProperty("height").GetInt32().Should().Be(1);
        pieces[1].GetProperty("seat").GetInt32().Should().Be(1);
    }

    [Fact(DisplayName = "Keeps adjacent cells of different seats in separate board pieces.")]
    public void ToJsonDocument_ShouldNotJoinAdjacentPiecesOfDifferentSeats()
    {
        var state = new SquaresState
        {
            Board = [[0, 0, 1, 1, 1]],
            CurrentPlayer = 0,
            Decks = [],
        };

        using var document = SquaresStateParser.ToJsonDocument(state);
        var pieces = document.RootElement.GetProperty("board").EnumerateArray().ToArray();

        pieces.Should().HaveCount(2);
        pieces[0].GetProperty("seat").GetInt32().Should().Be(0);
        pieces[0].GetProperty("width").GetInt32().Should().Be(2);
        pieces[1].GetProperty("seat").GetInt32().Should().Be(1);
        pieces[1].GetProperty("x").GetInt32().Should().Be(2);
        pieces[1].GetProperty("width").GetInt32().Should().Be(3);
    }

    [Fact(DisplayName = "Restores the board, current player and decks from JSON.")]
    public void FromJsonDocument_ShouldRestoreBoardCurrentPlayerAndDecks()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "rows": 2,
              "columns": 3,
              "board": [
                { "x": 0, "y": 0, "height": 2, "width": 1, "seat": 0 },
                { "x": 2, "y": 1, "height": 1, "width": 1, "seat": 1 }
              ],
              "currentPlayer": 1,
              "decks": [
                [{ "height": 1, "width": 2, "seat": 0 }],
                [{ "height": 1, "width": 1, "seat": 1 }]
              ]
            }
            """);

        var state = SquaresStateParser.FromJsonDocument(document);

        state.Board.Should().BeEquivalentTo(new[]
        {
            new short[] { 0, -1, -1 },
            new short[] { 0, -1, 1 },
        });
        state.CurrentPlayer.Should().Be((short)1);
        state.Decks.Should().HaveCount(2);
        state.Decks[0].Should().ContainSingle().Which.Should().BeEquivalentTo(
            new SquaresDeckPiece { Height = 1, Width = 2, Seat = 0 });
        state.Decks[1].Should().ContainSingle().Which.Should().BeEquivalentTo(
            new SquaresDeckPiece { Height = 1, Width = 1, Seat = 1 });
    }

    [Fact(DisplayName = "Preserves the state after a JSON round trip.")]
    public void RoundTrip_ShouldPreserveBoardCurrentPlayerAndDecks()
    {
        var original = new SquaresState
        {
            Board =
            [
                [0, 0, -1, 2],
                [0, -1, 1, 1],
                [-1, -1, 1, -1],
            ],
            CurrentPlayer = 2,
            Decks =
            [
                [new SquaresDeckPiece { Height = 1, Width = 1, Seat = 0 }],
                [new SquaresDeckPiece { Height = 2, Width = 1, Seat = 1 }],
                [new SquaresDeckPiece { Height = 1, Width = 3, Seat = 2 }],
            ],
        };

        using var document = SquaresStateParser.ToJsonDocument(original);
        var restored = SquaresStateParser.FromJsonDocument(document);

        restored.Board.Should().BeEquivalentTo(original.Board);
        restored.CurrentPlayer.Should().Be(original.CurrentPlayer);
        restored.Decks.Should().BeEquivalentTo(original.Decks);
    }

    [Fact(DisplayName = "Rejects a board size that is not positive.")]
    public void FromJsonDocument_ShouldThrowWhenBoardSizeIsNotPositive()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "rows": 0,
              "columns": 3,
              "board": [],
              "currentPlayer": 0,
              "decks": []
            }
            """);

        Action act = () => SquaresStateParser.FromJsonDocument(document);

        act.Should().Throw<JsonException>()
            .WithMessage("*rows and columns*");
    }

    [Fact(DisplayName = "Rejects a board piece that lies outside the board.")]
    public void FromJsonDocument_ShouldThrowWhenBoardPieceIsOutOfBounds()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "rows": 2,
              "columns": 2,
              "board": [
                { "x": 1, "y": 0, "height": 1, "width": 2, "seat": 0 }
              ],
              "currentPlayer": 0,
              "decks": []
            }
            """);

        Action act = () => SquaresStateParser.FromJsonDocument(document);

        act.Should().Throw<JsonException>()
            .WithMessage("*out of board bounds*");
    }

    [Fact(DisplayName = "Lets later overlapping board pieces override earlier ones.")]
    public void FromJsonDocument_ShouldApplyOverlappingBoardPiecesInOrder()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "rows": 2,
              "columns": 2,
              "board": [
                { "x": 0, "y": 0, "height": 1, "width": 2, "seat": 0 },
                { "x": 1, "y": 0, "height": 1, "width": 1, "seat": 1 }
              ],
              "currentPlayer": 0,
              "decks": []
            }
            """);

        var state = SquaresStateParser.FromJsonDocument(document);

        state.Board.Should().BeEquivalentTo(new[]
        {
            new short[] { 0, 1 },
            new short[] { -1, -1 },
        });
    }

    [Fact(DisplayName = "Preserves a move after a JSON round trip.")]
    public void MoveRoundTrip_ShouldPreserveMove()
    {
        var move = new SquaresMove
        {
            Seat = 1,
            X = 2,
            Y = 3,
            Height = 4,
            Width = 5,
        };

        using var document = SquaresStateParser.MoveToJsonDocument(move);
        var restored = SquaresStateParser.MoveFromJsonDocument(document);

        restored.Should().BeEquivalentTo(move);
    }

    [Fact(DisplayName = "Reads move fields written in camelCase.")]
    public void MoveFromJsonDocument_ShouldReadCamelCaseFields()
    {
        using var document = JsonDocument.Parse(
            """
            { "seat": 0, "x": 7, "y": 8, "height": 2, "width": 3 }
            """);

        var move = SquaresStateParser.MoveFromJsonDocument(document);

        move.Should().BeEquivalentTo(new SquaresMove
        {
            Seat = 0,
            X = 7,
            Y = 8,
            Height = 2,
            Width = 3,
        });
    }

    [Fact(DisplayName = "Merges overlapping, adjacent and stacked same-seat pieces during parse -> serialize, reducing the number of board pieces.")]
    public void ParseThenSerialize_ShouldReduceNumberOfBoardPieces()
    {
        using var input = JsonDocument.Parse(
            """
            {
              "rows": 2,
              "columns": 4,
              "board": [
                { "x": 0, "y": 0, "height": 1, "width": 1, "seat": 0 },
                { "x": 1, "y": 0, "height": 1, "width": 2, "seat": 0 },
                { "x": 0, "y": 1, "height": 1, "width": 3, "seat": 0 },
                { "x": 0, "y": 0, "height": 2, "width": 3, "seat": 0 },
                { "x": 3, "y": 0, "height": 1, "width": 1, "seat": 1 },
                { "x": 3, "y": 1, "height": 1, "width": 1, "seat": 1 }
              ],
              "currentPlayer": 0,
              "decks": []
            }
            """);

        input.RootElement.GetProperty("board").GetArrayLength().Should().Be(6);

        var state = SquaresStateParser.FromJsonDocument(input);
        using var output = SquaresStateParser.ToJsonDocument(state);
        var pieces = output.RootElement.GetProperty("board").EnumerateArray().ToArray();

        pieces.Should().HaveCount(2);

        pieces[0].GetProperty("x").GetInt32().Should().Be(0);
        pieces[0].GetProperty("y").GetInt32().Should().Be(0);
        pieces[0].GetProperty("width").GetInt32().Should().Be(3);
        pieces[0].GetProperty("height").GetInt32().Should().Be(2);
        pieces[0].GetProperty("seat").GetInt32().Should().Be(0);

        pieces[1].GetProperty("x").GetInt32().Should().Be(3);
        pieces[1].GetProperty("y").GetInt32().Should().Be(0);
        pieces[1].GetProperty("width").GetInt32().Should().Be(1);
        pieces[1].GetProperty("height").GetInt32().Should().Be(2);
        pieces[1].GetProperty("seat").GetInt32().Should().Be(1);
    }

    private static short[][] EmptyBoard(int rows, int columns)
    {
        return Enumerable.Range(0, rows)
            .Select(_ => Enumerable.Repeat(SquaresState.EmptySeat, columns).ToArray())
            .ToArray();
    }
}
