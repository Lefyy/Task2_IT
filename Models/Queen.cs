using System;

namespace Task2.Models;

public class Queen : ChessPiece
{
    public override string PieceName => "Ферзь";

    public Queen(PieceColor color, BoardPosition position)
        : base(color, position)
    {
    }

    protected override bool CanMoveTo(BoardPosition targetPosition, ChessBoard board)
    {
        var sameRow = Position.Row == targetPosition.Row;
        var sameColumn = Position.Column == targetPosition.Column;
        var diagonal = Math.Abs(targetPosition.Row - Position.Row) == Math.Abs(targetPosition.Column - Position.Column);

        return sameRow || sameColumn || diagonal;
    }
}
