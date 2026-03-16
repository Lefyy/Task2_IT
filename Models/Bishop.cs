using System;

namespace Task2.Models;

public class Bishop : ChessPiece
{
    public override string PieceName => "Слон";

    public Bishop(PieceColor color, BoardPosition position)
        : base(color, position)
    {
    }

    protected override bool CanMoveTo(BoardPosition targetPosition, ChessBoard board)
    {
        var rowDelta = Math.Abs(targetPosition.Row - Position.Row);
        var columnDelta = Math.Abs(targetPosition.Column - Position.Column);
        return rowDelta == columnDelta;
    }
}
