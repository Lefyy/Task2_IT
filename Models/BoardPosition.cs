using System;

namespace Task2.Models;

public readonly struct BoardPosition : IEquatable<BoardPosition>
{
    public int Row { get; }
    public int Column { get; }

    public BoardPosition(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public bool Equals(BoardPosition other)
    {
        return Row == other.Row && Column == other.Column;
    }

    public override bool Equals(object? obj)
    {
        return obj is BoardPosition other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Row, Column);
    }

    public static bool operator ==(BoardPosition left, BoardPosition right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(BoardPosition left, BoardPosition right)
    {
        return !(left == right);
    }

    public override string ToString()
    {
        var file = (char)('A' + Column);
        return $"{file}{Row + 1}";
    }

    public static bool TryParse(string? columnText, string? rowText, out BoardPosition position, out string error)
    {
        position = default;

        if (string.IsNullOrWhiteSpace(columnText) || string.IsNullOrWhiteSpace(rowText))
        {
            error = "Введите колонку (A-H) и строку (1-8).";
            return false;
        }

        var columnChar = char.ToUpperInvariant(columnText.Trim()[0]);
        if (columnChar < 'A' || columnChar > 'H')
        {
            error = "Колонка должна быть буквой от A до H.";
            return false;
        }

        if (!int.TryParse(rowText.Trim(), out var rowNumber) || rowNumber < 1 || rowNumber > 8)
        {
            error = "Строка должна быть числом от 1 до 8.";
            return false;
        }

        position = new BoardPosition(rowNumber - 1, columnChar - 'A');
        error = string.Empty;
        return true;
    }
}
