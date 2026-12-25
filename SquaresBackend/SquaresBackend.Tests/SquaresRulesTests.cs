using System.Text.Json;
using FluentAssertions;
using SquaresBackend.Games;
using SquaresBackend.Games.Squares;

namespace SquaresBackend.Tests;

public class SquaresRulesTests
{
    private readonly SquaresRules _rules = new();

    [Fact(DisplayName = "Creates an empty 10x10 board with three pieces per player and zero scores.")]
    public void GetInitialState_ShouldCreateEmptyBoardAndDecks()
    {
        using var document = _rules.GetInitialState();
        var state = SquaresStateParser.FromJsonDocument(document);

        state.Board.Should().HaveCount(10);
        state.Board.Should().OnlyContain(row => row.Length == 10);
        state.Board.SelectMany(row => row)
            .Should().OnlyContain(cell => cell == SquaresState.EmptySeat);
        state.CurrentPlayer.Should().Be((short)0);
        state.Decks.Should().HaveCount(2);

        for (short seat = 0; seat < 2; seat++)
        {
            state.Decks[seat].Should().HaveCount(3);
            state.Decks[seat].Should().OnlyContain(piece =>
                piece.Seat == seat
                && piece.Height >= 1 && piece.Height <= 4
                && piece.Width >= 1 && piece.Width <= 4);
        }

        state.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 0,
            [1] = 0,
        });
    }

    [Fact(DisplayName = "Places the first piece on the red corner, replaces it in the deck, passes the turn and updates the score.")]
    public void ApplyMove_FirstMoveOnRedCorner_ShouldSucceed()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1), (2, 2), (1, 2)),
                Deck(1, (1, 1), (2, 2), (1, 2)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 0, height: 1, width: 1);

        using var resultDocument = _rules.ApplyMove(state, move, seat: 0);
        var result = SquaresStateParser.FromJsonDocument(resultDocument);

        result.Board[0][0].Should().Be((short)0);
        result.CurrentPlayer.Should().Be((short)1);
        result.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 1,
            [1] = 0,
        });
        result.Decks[0].Should().HaveCount(3);
        result.Decks[0].Should().OnlyContain(piece =>
            piece.Seat == 0
            && piece.Height >= 1 && piece.Height <= 4
            && piece.Width >= 1 && piece.Width <= 4);
    }

    [Fact(DisplayName = "Places the first blue piece on the bottom-right corner and updates the score.")]
    public void ApplyMove_FirstMoveOnBlueCorner_ShouldSucceed()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 1,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 1, x: 2, y: 2, height: 1, width: 1);

        using var resultDocument = _rules.ApplyMove(state, move, seat: 1);
        var result = SquaresStateParser.FromJsonDocument(resultDocument);

        result.Board[2][2].Should().Be((short)1);
        result.CurrentPlayer.Should().Be((short)0);
        result.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 0,
            [1] = 1,
        });
    }

    [Fact(DisplayName = "Rejects a first move that does not cover the player's corner.")]
    public void ApplyMove_FirstMoveWithoutCorner_ShouldThrow()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 1, y: 1, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*corner*");
    }

    [Fact(DisplayName = "Rejects a move with a piece that is not in the player's deck.")]
    public void ApplyMove_PieceNotInDeck_ShouldThrow()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 0,
            decks:
            [
                Deck(0, (2, 2)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 0, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*deck*");
    }

    [Fact(DisplayName = "Rejects a move that goes beyond the board bounds.")]
    public void ApplyMove_OutOfBounds_ShouldThrow()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 2)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 2, y: 0, height: 1, width: 2);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*bounds*");
    }

    [Fact(DisplayName = "Rejects a move that touches an opponent's cell.")]
    public void ApplyMove_OpponentCell_ShouldThrow()
    {
        var board = EmptyBoard(3, 3);
        board[0][0] = 0;
        board[1][0] = 1;

        using var state = CreateState(
            board,
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 1, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*another player*");
    }

    [Fact(DisplayName = "Rejects a non-first move that does not touch the player's cells.")]
    public void ApplyMove_NoAdjacentOwnCell_ShouldThrow()
    {
        var board = EmptyBoard(3, 3);
        board[0][0] = 0;

        using var state = CreateState(
            board,
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 2, y: 2, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*touch*");
    }

    [Fact(DisplayName = "Places a non-first piece that touches the player's cells and updates the score.")]
    public void ApplyMove_AdjacentToOwnCell_ShouldSucceed()
    {
        var board = EmptyBoard(3, 3);
        board[0][0] = 0;

        using var state = CreateState(
            board,
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 1, height: 1, width: 1);

        using var resultDocument = _rules.ApplyMove(state, move, seat: 0);
        var result = SquaresStateParser.FromJsonDocument(resultDocument);

        result.Board[0][0].Should().Be((short)0);
        result.Board[1][0].Should().Be((short)0);
        result.CurrentPlayer.Should().Be((short)1);
        result.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 2,
            [1] = 0,
        });
    }

    [Fact(DisplayName = "Counts every newly colored cell in the player's score.")]
    public void ApplyMove_ShouldAddNewlyColoredCellsToScore()
    {
        var board = EmptyBoard(3, 3);
        board[0][0] = 0;

        using var state = CreateState(
            board,
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 2)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 1, height: 1, width: 2);

        using var resultDocument = _rules.ApplyMove(state, move, seat: 0);
        var result = SquaresStateParser.FromJsonDocument(resultDocument);

        result.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 3,
            [1] = 0,
        });
    }

    [Fact(DisplayName = "Does not count cells that were already colored in the player's color again.")]
    public void ApplyMove_OverOwnCells_ShouldNotIncreaseScore()
    {
        var board = EmptyBoard(3, 3);
        board[0][0] = 0;
        board[0][1] = 0;
        board[1][0] = 0;
        board[1][1] = 0;

        using var state = CreateState(
            board,
            currentPlayer: 0,
            decks:
            [
                Deck(0, (2, 2)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 0, height: 2, width: 2);

        using var resultDocument = _rules.ApplyMove(state, move, seat: 0);
        var result = SquaresStateParser.FromJsonDocument(resultDocument);

        result.Board[0][0].Should().Be((short)0);
        result.Scores.Should().BeEquivalentTo(new Dictionary<short, int>
        {
            [0] = 4,
            [1] = 0,
        });
    }

    [Fact(DisplayName = "Rejects a move made out of turn.")]
    public void ApplyMove_WrongTurn_ShouldThrow()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 1,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 0, x: 0, y: 0, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*not this player's turn*");
    }

    [Fact(DisplayName = "Rejects a move whose seat does not match the acting seat.")]
    public void ApplyMove_SeatMismatch_ShouldThrow()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 1, x: 0, y: 0, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 0);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*does not match*");
    }

    [Fact(DisplayName = "Rejects an unknown seat.")]
    public void ApplyMove_InvalidSeat_ShouldThrow()
    {
        using var state = CreateState(
            EmptyBoard(3, 3),
            currentPlayer: 0,
            decks:
            [
                Deck(0, (1, 1)),
                Deck(1, (1, 1)),
            ]);
        using var move = CreateMove(seat: 2, x: 0, y: 0, height: 1, width: 1);

        Action act = () => _rules.ApplyMove(state, move, seat: 2);

        act.Should().Throw<InvalidMoveException>()
            .WithMessage("*Invalid seat*");
    }

    private static JsonDocument CreateState(
        short[][] board,
        short currentPlayer,
        SquaresDeckPiece[][] decks)
    {
        return SquaresStateParser.ToJsonDocument(new SquaresState
        {
            Board = board,
            CurrentPlayer = currentPlayer,
            Decks = decks,
            Scores = new Dictionary<short, int>
            {
                [0] = 0,
                [1] = 0,
            },
        });
    }

    private static JsonDocument CreateMove(
        short seat,
        short x,
        short y,
        short height,
        short width)
    {
        return SquaresStateParser.MoveToJsonDocument(new SquaresMove
        {
            Seat = seat,
            X = x,
            Y = y,
            Height = height,
            Width = width,
        });
    }

    private static short[][] EmptyBoard(int rows, int columns)
    {
        return Enumerable.Range(0, rows)
            .Select(_ => Enumerable.Repeat(SquaresState.EmptySeat, columns).ToArray())
            .ToArray();
    }

    private static SquaresDeckPiece[] Deck(short seat, params (short Height, short Width)[] pieces)
    {
        return pieces
            .Select(piece => new SquaresDeckPiece
            {
                Seat = seat,
                Height = piece.Height,
                Width = piece.Width,
            })
            .ToArray();
    }
}
