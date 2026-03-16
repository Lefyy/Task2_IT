using CommunityToolkit.Mvvm.ComponentModel;
using Task2.Models;

namespace Task2.ViewModels;

public partial class BoardCellViewModel : ViewModelBase
{
    [ObservableProperty]
    private ChessPiece? _piece;

    [ObservableProperty]
    private bool _isSelected;

    public int Row { get; }
    public int Column { get; }

    public string PositionLabel => $"{(char)('A' + Column)}{Row + 1}";

    public bool IsDarkSquare => (Row + Column) % 2 == 1;

    public string CellBackground => IsDarkSquare ? "#B58863" : "#F0D9B5";

    public string CellBorderBrush => IsSelected ? "#2F80ED" : "#00000020";

    public double CellBorderThickness => IsSelected ? 3 : 1;

    public string PieceSymbol
    {
        get
        {
            if (Piece is null)
            {
                return string.Empty;
            }

            return Piece switch
            {
                Queen => Piece.Color == PieceColor.White ? "♕" : "♛",
                Rook => Piece.Color == PieceColor.White ? "♖" : "♜",
                Bishop => Piece.Color == PieceColor.White ? "♗" : "♝",
                _ => "?"
            };
        }
    }

    public BoardCellViewModel(int row, int column)
    {
        Row = row;
        Column = column;
    }

    partial void OnPieceChanged(ChessPiece? value)
    {
        OnPropertyChanged(nameof(PieceSymbol));
    }

    partial void OnIsSelectedChanged(bool value)
    {
        OnPropertyChanged(nameof(CellBorderBrush));
        OnPropertyChanged(nameof(CellBorderThickness));
    }
}
