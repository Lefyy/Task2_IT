using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Task2.Models;

public class ChessBoard
{
    public ObservableCollection<ChessPiece> Pieces { get; } = new();

    public bool IsInside(BoardPosition position)
    {
        return position.Row is >= 0 and < 8 && position.Column is >= 0 and < 8;
    }

    public ChessPiece? GetPieceAt(BoardPosition position)
    {
        return Pieces.FirstOrDefault(piece => piece.Position == position);
    }

    public bool IsPathClear(BoardPosition from, BoardPosition to)
    {
        var rowStep = Math.Sign(to.Row - from.Row);
        var columnStep = Math.Sign(to.Column - from.Column);

        var row = from.Row + rowStep;
        var column = from.Column + columnStep;

        while (row != to.Row || column != to.Column)
        {
            if (GetPieceAt(new BoardPosition(row, column)) is not null)
            {
                return false;
            }

            row += rowStep;
            column += columnStep;
        }

        return true;
    }

    public void AddPiece(ChessPiece piece)
    {
        Pieces.Add(piece);
    }

    public void RemovePiece(ChessPiece piece)
    {
        Pieces.Remove(piece);
    }
}
