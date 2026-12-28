namespace Gambit.Core;

/// <summary>
/// One evaluation from the engine. The score is for the side to move.
/// Either CentiPawns or MateIn is set, never both.
/// </summary>
/// <param name="MateIn">Moves until mate. Negative means the side to move is getting mated.</param>
/// <param name="BestLines">Moves as from/to squares, e.g. e2e4. The first one is the best move.</param>
public record EngineEval(int Depth, int? CentiPawns, int? MateIn, List<string> BestLines)
{
    public override string ToString()
    {
        var score = MateIn is not null ? $"mate {MateIn}" : $"cp {CentiPawns}";
        return $"depth {Depth}, {score}, line: {string.Join(' ', BestLines)}";
    }
}
