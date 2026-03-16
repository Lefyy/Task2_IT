using CommunityToolkit.Mvvm.ComponentModel;

namespace Task2.Models;

public abstract partial class ChessPiece : ObservableObject
{
    public PieceColor Color { get; }

    [ObservableProperty]
    private BoardPosition _position;

    public abstract string PieceName { get; }

    public string Description => $"{PieceName} ({Color}) — {Position}";

    protected ChessPiece(PieceColor color, BoardPosition position)
    {
        Color = color;
        _position = position;
    }

    partial void OnPositionChanged(BoardPosition value)
    {
        OnPropertyChanged(nameof(Description));
    }

    public bool TryMove(BoardPosition targetPosition, ChessBoard board, out string message)
    {
        if (!board.IsInside(targetPosition))
        {
            message = "Целевая клетка вне доски.";
            return false;
        }

        if (targetPosition == Position)
        {
            message = "Фигура уже находится на этой клетке.";
            return false;
        }

        if (!CanMoveTo(targetPosition, board))
        {
            message = $"{PieceName} не может так ходить.";
            return false;
        }

        if (!board.IsPathClear(Position, targetPosition))
        {
            message = "Ход невозможен: на пути есть другая фигура.";
            return false;
        }

        var pieceAtTarget = board.GetPieceAt(targetPosition);
        if (pieceAtTarget is not null)
        {
            if (pieceAtTarget.Color == Color)
            {
                message = "Нельзя занять клетку своей фигуры.";
                return false;
            }

            board.RemovePiece(pieceAtTarget);
            Position = targetPosition;
            message = $"{PieceName} выполнил взятие на клетке {targetPosition}.";
            return true;
        }

        Position = targetPosition;
        message = $"{PieceName} перемещён на клетку {targetPosition}.";
        return true;
    }

    protected abstract bool CanMoveTo(BoardPosition targetPosition, ChessBoard board);
}
