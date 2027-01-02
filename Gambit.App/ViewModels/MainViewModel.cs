using System;
using System.Collections.Generic;
using System.Linq;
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
    public partial List<MoveViewModel> Moves { get; set; } = new List<MoveViewModel>();
    

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(Eval))]
    [NotifyPropertyChangedFor(nameof(WhiteBarPercent))]
    public partial int MoveIndex { get; set; } = -1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Eval))]
    [NotifyPropertyChangedFor(nameof(WhiteBarPercent))]
    public partial List<EngineEval?> GameAnalysis { get; set; } = new List<EngineEval?>();

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(Eval))]
    public partial List<MoveReview> MoveReviews { get; set; } = new List<MoveReview>();

    // null when there's no game loaded, or the analysis isn't ready yet
    public EvalViewModel? Eval
    {
        get
        {
            var index = MoveIndex + 1;
            if (index >= GameAnalysis.Count)
            {
                return null;
            }

            // no move has been played at the starting position, so there's no eval before it
            var before = MoveIndex >= 0 ? GameAnalysis[MoveIndex] : null;
            // reviews are set after the evals, so there may not be one yet
            var review = MoveIndex >= 0 && MoveIndex < MoveReviews.Count ? MoveReviews[MoveIndex] : null;
            return new EvalViewModel(before, GameAnalysis[index], review);
        }
    }

    public double WhiteBarPercent
    {
        get
        {
            var index = MoveIndex + 1;
            return index < GameAnalysis.Count
                ? EvalBar.WhitePercent(GameAnalysis[index], Positions[index])
                : EvalBar.Even;
        }
    }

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
        // Evals = GenerateCombinedEvals(GameAnalysis, MoveReviews);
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
