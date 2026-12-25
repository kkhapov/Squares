using System.Text.Json;
using FluentAssertions;
using SquaresBackend.Games.Squares;

namespace SquaresBackend.Tests;

public class SquaresStateParserTests
{
    [Fact(DisplayName = "Serializes the state DTO with a two-dimensional board as camelCase JSON.")]
    public void ToJsonDocument_ShouldSerializeState()
    {
        var state = new SquaresState
        {
            Board =
            [
                [0, 0, -1],
                [0, -1, 1],
            ],
            CurrentPlayer = 1,
            Decks =
            [
                [new SquaresDeckPiece { Height = 1, Width = 2, Seat = 0 }],
                [new SquaresDeckPiece { Height = 2, Width = 1, Seat = 1 }],
            ],
            Scores = new Dictionary<short, int>
            {
                [0] = 3,
                [1] = 1,
            },
        };

        using var document = SquaresStateParser.ToJsonDocument(state);
        var root = document.RootElement;

        root.GetProperty("currentPlayer").GetInt32().Should().Be(1);

        var board = root.GetProperty("board").EnumerateArray().ToArray();
        board.Should().HaveCount(2);
        board[0].EnumerateArray().Select(cell => cell.GetInt32())
            .Should().Equal(0, 0, -1);
        board[1].EnumerateArray().Select(cell => cell.GetInt32())
            .Should().Equal(0, -1, 1);

        root.GetProperty("decks").GetArrayLength().Should().Be(2);
        root.GetProperty("scores").GetProperty("0").GetInt32().Should().Be(3);
        root.GetProperty("scores").GetProperty("1").GetInt32().Should().Be(1);
    }

    [Fact(DisplayName = "Deserializes a two-dimensional board, current player, decks and scores.")]
    public void FromJsonDocument_ShouldDeserializeState()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "board": [
                [0, -1, -1],
                [0, -1, 1]
              ],
              "currentPlayer": 1,
              "decks": [
                [{ "height": 1, "width": 2, "seat": 0 }],
                [{ "height": 1, "width": 1, "seat": 1 }]
              ],
              "scores": { "0": 2, "1": 1 }
            }
            """);

        var state = SquaresStateParser.FromJsonDocument(document);

        state.Board.Should().BeEquivalentTo(new[]
        {
            new short[] { 0, -1, -1 },
            new short[] { 0, -1, 1 },
        }, options => options.WithStrictOrdering());
        state.CurrentPlayer.Should().Be((short)1);
        state.Decks.Should().HaveCount(2);
        state.Decks[0].Should().ContainSingle().Which.Should().BeEquivalentTo(
            new SquaresDeckPiece { Height = 1, Width = 2, Seat = 0 });
        state.Decks[1].Should().ContainSingle().Which.Should().BeEquivalentTo(
            new SquaresDeckPiece { Height = 1, Width = 1, Seat = 1 });
        state.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 2,
            [1] = 1,
        });
    }

    [Fact(DisplayName = "Preserves the state after a JSON round trip.")]
    public void RoundTrip_ShouldPreserveState()
    {
        var original = new SquaresState
        {
            Board =
            [
                [0, 0, -1, -1],
                [0, -1, 1, 1],
                [-1, -1, 1, -1],
            ],
            CurrentPlayer = 1,
            Decks =
            [
                [new SquaresDeckPiece { Height = 1, Width = 1, Seat = 0 }],
                [new SquaresDeckPiece { Height = 2, Width = 1, Seat = 1 }],
            ],
            Scores = new Dictionary<short, int>
            {
                [0] = 3,
                [1] = 3,
            },
        };

        using var document = SquaresStateParser.ToJsonDocument(original);
        var restored = SquaresStateParser.FromJsonDocument(document);

        restored.Board.Should().BeEquivalentTo(original.Board);
        restored.CurrentPlayer.Should().Be(original.CurrentPlayer);
        restored.Decks.Should().BeEquivalentTo(original.Decks);
        restored.Scores.Should().BeEquivalentTo(original.Scores);
    }

    [Fact(DisplayName = "Rejects a state without a board.")]
    public void FromJsonDocument_ShouldThrowWhenBoardIsMissing()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "board": [],
              "currentPlayer": 0,
              "decks": []
            }
            """);

        Action act = () => SquaresStateParser.FromJsonDocument(document);

        act.Should().Throw<JsonException>()
            .WithMessage("*contain a board*");
    }

    [Fact(DisplayName = "Rejects a non-rectangular board.")]
    public void FromJsonDocument_ShouldThrowWhenBoardIsNotRectangular()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "board": [
                [0, -1, -1],
                [0, -1]
              ],
              "currentPlayer": 0,
              "decks": []
            }
            """);

        Action act = () => SquaresStateParser.FromJsonDocument(document);

        act.Should().Throw<JsonException>()
            .WithMessage("*rectangular*");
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
}
