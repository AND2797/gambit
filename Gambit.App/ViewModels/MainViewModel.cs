using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial BoardViewModel Board { get; set; }
    
    [ObservableProperty] public partial string PgnText { get; set; } = string.Empty;

    [ObservableProperty] public partial List<Position> Positions { get; set; } = new List<Position>();
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Moves))]
    public partial List<MoveViewModel> Moves { get; set; }
    

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(EvalText))]
    public partial int MoveIndex { get; set; } = -1;

    public string EvalText
    {
        get
        {
            // MoveIndex is -1 so that App displays the game state from default position
            var index = MoveIndex + 1;
            if (Positions.Count == 0)
            {
                return string.Empty;
            }
            if (index >= GameAnalysis.Count)
            {
                return "Analysing...";
            }
            
            var eval = GameAnalysis[index];
            if (eval == null)
            {
                return "GAME END";
            }

            var label = "";
            if (MoveIndex > -1 && MoveIndex < MoveReviews.Count)
            {
                label = MoveReviews[MoveIndex].Label == MoveLabel.None ? "" : MoveReviews[MoveIndex].Label.ToString();
            }
            
            if (eval.MateIn != null)
            {
                return $"#{eval.MateIn}, {string.Join(" ", eval.BestLines)}, {eval.Depth}\n{label}";
            }


            var centiPawns = (eval.CentiPawns / 100.0)?.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
            return $"{centiPawns}, {string.Join(" ", eval.BestLines)}\n{label}";
        }
    }


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EvalText))]
    public partial List<EngineEval?> GameAnalysis { get; set; } = new List<EngineEval?>();

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(EvalText))]
    public partial List<MoveReview> MoveReviews { get; set; } = new List<MoveReview>();
    
    private StockfishEngine? _engine { get; set; }
    
    private GameAnalyser? _analyser { get; set; }
    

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
    private async Task LoadPgnAsync()
    {
        var positions = PgnParser.ParsePgn(PgnText);
        if (positions.Count == 0)
        {
            return;
        }
        PgnText = string.Empty;

        Positions = positions;
        
        // Moves = positions.Skip(1).ToList();
        
        var movesTemp = new List<MoveViewModel>();
        foreach (var pos in Positions.Skip(1))
        {
            var move = new MoveViewModel(pos);
            movesTemp.Add(move);
        }
        Moves = movesTemp;
        
        // Wipe previous eval only after we've successfully parsed new PGN
        GameAnalysis = new List<EngineEval?>();
        MoveIndex = -1;
        Board = new BoardViewModel(FenParser.Parse(Positions[0].Fen));
        try
        {
            await AnalyseGameAsync(Positions, 15);
        }
        catch (Exception ex)
        {
           Console.WriteLine(ex.Message); 
        }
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

    private async Task AnalyseGameAsync(IReadOnlyList<Position> positions, int depth)
    {
        GameAnalysis = await _analyser.AnalyseGameAsync(positions, depth);
        MoveReviews = MoveReviewer.GenerateGameReview(GameAnalysis, Positions);
        for (var m = 0; m < MoveReviews.Count; m++)
        {
            if (MoveReviews[m] == null)
            {
                continue;
            }
            switch (MoveReviews[m].Label)
            {
                case MoveLabel.Inaccuracy:
                    Moves[m].Marker = "?!";
                    break;
                case MoveLabel.Blunder:
                    Moves[m].Marker = "??";
                    break;
                case MoveLabel.Mistake:
                    Moves[m].Marker = "?";
                    break;
            }
        }
    }

    public async Task InitializeAsync()
    {
        try
        {
            await _engine.StartUciAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Dispose()
    {
        _engine?.Dispose();
    }
}
