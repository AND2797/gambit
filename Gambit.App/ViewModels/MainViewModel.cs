using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Schema;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;
using Microsoft.Win32.SafeHandles;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; } = string.Empty;

    [ObservableProperty] public partial List<Position> Positions { get; set; } = new List<Position>();
    
    [ObservableProperty] public partial List<Position> Moves { get; set; } = new List<Position>();

    [ObservableProperty] public partial int MoveIndex { get; set; } = -1;
    
    [ObservableProperty] public partial List<EngineEval?> GameAnalysis { get; set; }
    
    private StockfishEngine? _engine { get; set; }
    
    private GameAnalyser _analyser { get; set; }
    
    

    public MainViewModel()
    {
        var fen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR";
        var board = FenParser.Parse(fen);
        Board = new BoardViewModel(board);
    }

    public MainViewModel(StockfishEngine engine, GameAnalyser analyser): this()
    {
       _engine = engine; 
       _analyser = analyser;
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
        _ = AnalyseGameAsync(Positions, 10);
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
        // _ = AnalyseCurrentAsync(pos.Fen, 10);
    }

    private async Task AnalyseGameAsync(IReadOnlyList<Position> positions, int depth)
    {
        GameAnalysis = await _analyser.AnalyseGameAsync(positions, depth);
    }

    private async Task AnalyseCurrentAsync(string fen, int depth)
    {
        try
        {
            var engineEval = await _engine.AnalyseAsync(fen, depth);
            Console.WriteLine(engineEval);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    
    public async Task InitializeAsync()
    {
        await _engine.StartUciAsync();
    }

    public void Dispose()
    {
        _engine?.Dispose();
    }
}
