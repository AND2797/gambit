namespace Gambit.Core.Tests;

public class EngineEvalTests
{
    [Theory]
    [InlineData(35, null, -35, null)]
    [InlineData(-120, null, 120, null)]
    [InlineData(0, null, 0, null)]
    [InlineData(null, 3, null, -3)]
    [InlineData(null, -2, null, 2)]
    public void FlippedNegatesTheScore(int? centiPawns, int? mateIn, int? expectedCentiPawns, int? expectedMateIn)
    {
        var bestLines = new List<string> { "e2e4", "e7e5" };

        var flipped = new EngineEval(10, centiPawns, mateIn, bestLines).Flipped();

        Assert.Equal(expectedCentiPawns, flipped.CentiPawns);
        Assert.Equal(expectedMateIn, flipped.MateIn);
        Assert.Equal(10, flipped.Depth);
        Assert.Equal(bestLines, flipped.BestLines);
    }
}
