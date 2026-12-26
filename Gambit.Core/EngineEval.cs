namespace Gambit.Core;

public record EngineEval(int Depth, int? CentiPawns, int? MateIn, List<string> BestLines)
{
    public int Depth;
    public int? Centipawns;
    public int? MateIn;
    public List<string> BestLines;
}