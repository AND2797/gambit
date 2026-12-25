using System.Collections.Generic;
using Chess;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;
using Position = Gambit.Core.Position;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; }

    private List<Position> _positions = new List<Position>();
    
    private int moveIndex { get; set; }
    
    

    public MainViewModel()
    {
        var fen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR";
        var board = FenParser.Parse(fen);
        Board = new BoardViewModel(board);
    }

    [RelayCommand]
    private void LoadPgn()
    {
        var board = ChessBoard.LoadFromPgn(PgnText);
        var totalMoves = board.Moves().Length + 1; // since we are starting from -1
        for (var mov = -1; mov < totalMoves; mov++)
        {
            board.MoveIndex = mov;
            var currFen = board.ToFen();
            var currSan = mov > 0 ? board.ExecutedMoves[mov].San : null;
            var position = new Position(currFen, currSan);
            _positions.Add(position);
        }

        moveIndex = -1;
        board.MoveIndex = moveIndex;
        Board = new BoardViewModel(FenParser.Parse(board.ToFen()));
    }

    [RelayCommand]
    private void PrevMove()
    {
       moveIndex--;
       var pos = _positions[moveIndex];
       Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }

    [RelayCommand]
    private void NextMove()
    {
        moveIndex++;
        var pos = _positions[moveIndex];
        Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }
}
