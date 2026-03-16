namespace Task2.Models;

public class Rook : ChessPiece
{
    public override string PieceName => "Ладья";

    public Rook(PieceColor color, BoardPosition position)
        : base(color, position)
    {
    }

    protected override bool CanMoveTo(BoardPosition targetPosition, ChessBoard board)
    {
        return Position.Row == targetPosition.Row || Position.Column == targetPosition.Column;
    }
}
