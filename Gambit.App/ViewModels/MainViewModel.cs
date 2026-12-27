using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; } = string.Empty;

    [ObservableProperty] public partial List<Position> Positions { get; set; } = new List<Position>();
    
    [ObservableProperty] public partial List<Position> Moves { get; set; } = new List<Position>();

    [ObservableProperty] public partial int MoveIndex { get; set; } = -1;
    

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
        Moves = positions.Skip(1).ToList();
        MoveIndex = -1;
        Board = new BoardViewModel(FenParser.Parse(Positions[0].Fen));
    }

    [RelayCommand]
    private void PrevMove()
    {
        if (MoveIndex <= -1)
        {
            return;
        }
        MoveIndex--;
    }

    [RelayCommand]
    private void NextMove()
    {
        if (MoveIndex >= Moves.Count - 1)
        {
            return;
        }
        MoveIndex++;
    }

    partial void OnMoveIndexChanged(int value)
    {
        var pos = Positions[value + 1];
        Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }
}
