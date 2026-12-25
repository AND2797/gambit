using Chess;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; }
    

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
        board.First();
        var fen = board.ToFen();
        Board = new BoardViewModel(FenParser.Parse(fen));
    }
}
