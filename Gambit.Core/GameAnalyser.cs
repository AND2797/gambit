namespace Gambit.Core;

public class GameAnalyser
{
    private StockfishEngine _engine { get; set; }

    public GameAnalyser(StockfishEngine engine)
    {
        _engine = engine;
    }
   
    // look into IProgress
    public async Task<List<EngineEval?>> AnalyseGameAsync(IReadOnlyList<Position> positions, int depth)
    {
        var evals = new List<EngineEval?>();
        foreach (var pos in positions)
        {
            var eval = await _engine.AnalyseAsync(pos.Fen, depth);
            evals.Add(eval);
            Console.WriteLine($"Analysed position {pos.MoveText}");
        }
        Console.WriteLine("Completed engine evals");
        return evals;
    }
    
}