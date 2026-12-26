using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; } = string.Empty;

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
        var positions = PgnParser.ParsePgn(PgnText);
        if (positions.Count == 0)
        {
            return;
        }

        _positions = positions;
        moveIndex = 0;
        Board = new BoardViewModel(FenParser.Parse(_positions[moveIndex].Fen));
    }

    [RelayCommand]
    private void PrevMove()
    {
        if (moveIndex <= 0)
        {
            return;
        }
        --moveIndex;
        var pos = _positions[moveIndex];
        Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }

    [RelayCommand]
    private void NextMove()
    {
        if (moveIndex >= _positions.Count - 1)
        {
            return;
        }
        ++moveIndex;
        var pos = _positions[moveIndex];
        Board = new BoardViewModel(FenParser.Parse(pos.Fen));
    }
}
