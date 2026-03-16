using System.Linq;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Task2.Models;

namespace Task2.ViewModels;


public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ChessBoard _board = new();

    public ObservableCollection<ChessPiece> Pieces => _board.Pieces;

    public ObservableCollection<BoardCellViewModel> BoardCells { get; } = new();

    [ObservableProperty]
    private ChessPiece? _selectedPiece;

    [ObservableProperty]
    private string _targetColumn = "A";

    [ObservableProperty]
    private string _targetRow = "1";

    [ObservableProperty]
    private string _statusMessage = "Выберите фигуру и выполните ход.";

    public MainWindowViewModel()
    {
        _board.AddPiece(new Queen(PieceColor.White, new BoardPosition(0, 3)));
        _board.AddPiece(new Rook(PieceColor.White, new BoardPosition(0, 0)));
        _board.AddPiece(new Bishop(PieceColor.Black, new BoardPosition(2, 2)));
        _board.AddPiece(new Queen(PieceColor.Black, new BoardPosition(7, 4)));
        _board.AddPiece(new Rook(PieceColor.Black, new BoardPosition(7, 7)));
        _board.AddPiece(new Bishop(PieceColor.White, new BoardPosition(4, 4)));

        for (var row = 0; row < 8; row++)
        {
            for (var column = 0; column < 8; column++)
            {
                BoardCells.Add(new BoardCellViewModel(row, column));
            }
        }

        SelectedPiece = Pieces.FirstOrDefault();
        RefreshBoard();
    }

    [RelayCommand]
    private void MoveSelectedPiece()
    {
        if (!TryParseTarget(out var targetPosition))
        {
            return;
        }

        ExecuteMove(targetPosition);
    }

    [RelayCommand]
    private void SelectCell(BoardCellViewModel? cell)
    {
        if (cell is null)
        {
            return;
        }

        var clickedPosition = new BoardPosition(cell.Row, cell.Column);
        var clickedPiece = _board.GetPieceAt(clickedPosition);

        if (SelectedPiece is null && clickedPiece is not null)
        {
            SelectedPiece = clickedPiece;
            StatusMessage = $"Выбрана фигура: {clickedPiece.Description}. Выберите клетку назначения.";
            HighlightSelection();
            return;
        }

        if (SelectedPiece is null)
        {
            StatusMessage = "Сначала выберите фигуру (кликните по клетке с фигурой).";
            return;
        }

        TargetColumn = ((char)('A' + cell.Column)).ToString();
        TargetRow = (cell.Row + 1).ToString();
        ExecuteMove(clickedPosition);
    }

    partial void OnSelectedPieceChanged(ChessPiece? value)
    {
        HighlightSelection();
    }

    private bool TryParseTarget(out BoardPosition targetPosition)
    {
        if (SelectedPiece is null)
        {
            StatusMessage = "Сначала выберите фигуру.";
            targetPosition = default;
            return false;
        }

        if (!BoardPosition.TryParse(TargetColumn, TargetRow, out targetPosition, out var parseError))
        {
            StatusMessage = parseError;
            return false;
        }

        return true;
    }

    private void ExecuteMove(BoardPosition targetPosition)
    {
        if (SelectedPiece is null)
        {
            StatusMessage = "Сначала выберите фигуру.";
            return;
        }

        if (SelectedPiece.TryMove(targetPosition, _board, out var moveMessage))
        {
            StatusMessage = $"Успех: {moveMessage}";
            SelectedPiece = _board.GetPieceAt(targetPosition);
            RefreshBoard();
            return;
        }

        StatusMessage = $"Ошибка: {moveMessage}";
        RefreshBoard();
    }

    private void RefreshBoard()
    {
        foreach (var cell in BoardCells)
        {
            cell.Piece = _board.GetPieceAt(new BoardPosition(cell.Row, cell.Column));
        }

        HighlightSelection();
    }

    private void HighlightSelection()
    {
        foreach (var cell in BoardCells)
        {
            cell.IsSelected = SelectedPiece is not null
                              && cell.Row == SelectedPiece.Position.Row
                              && cell.Column == SelectedPiece.Position.Column;
        }
    }

}
