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
    
    [ObservableProperty] public partial List<Position> Moves { get; set; } = new List<Position>();

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(EvalText))]
    public partial int MoveIndex { get; set; } = -1;

    public string EvalText
    {
        get
        {
            var index = MoveIndex + 1;
            var eval = GameAnalysis[index];
            if (eval == null)
            {
                return "GAME END";
            }
            
            return $"{eval.CentiPawns}, {string.Join(" ", eval.BestLines)}, {eval.Depth}";
        }
    }


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EvalText))]
    public partial List<EngineEval?> GameAnalysis { get; set; } = new List<EngineEval?>();
    
    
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
        GameAnalysis.Clear();
        var positions = PgnParser.ParsePgn(PgnText);
        PgnText = string.Empty;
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
    }

    private async Task AnalyseGameAsync(IReadOnlyList<Position> positions, int depth)
    {
        GameAnalysis = await _analyser.AnalyseGameAsync(positions, depth);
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
