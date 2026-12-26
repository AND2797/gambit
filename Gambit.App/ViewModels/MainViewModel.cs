using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; } = string.Empty;

    [ObservableProperty] public partial List<Position> Positions { get; set; } = new List<Position>();
    
    [ObservableProperty] public partial int MoveIndex { get; set; }
    
    

    public MainViewModel()
    {
        var fen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR";
        var board = FenParser.Parse(fen);
        Board = new BoardViewModel(board);
    }

    [RelayCommand]
    private void LoadPgn()
    {
        var positions = PgnParser.ParsePgn(PgnText);
        if (positions.Count == 0)
        {
            return;
        }

        Positions = positions;
        MoveIndex = 0;
        Board = new BoardViewModel(FenParser.Parse(Positions[MoveIndex].Fen));
    }

    [RelayCommand]
    private void PrevMove()
    {
        if (MoveIndex <= 0)
        {
            return;
        }
        --MoveIndex;
        var pos = Positions[MoveIndex];
        Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }

    [RelayCommand]
    private void NextMove()
    {
        if (MoveIndex >= Positions.Count - 1)
        {
            return;
        }
        ++MoveIndex;
        var pos = Positions[MoveIndex];
        Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }
}
