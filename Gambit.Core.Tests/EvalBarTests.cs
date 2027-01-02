namespace Gambit.Core.Tests;

public class EvalBarTests
{
    private const string WhiteToMove = "4k3/8/8/8/8/8/8/4K3 w - - 0 1";
    private const string BlackToMove = "4k3/8/8/8/8/8/8/4K3 b - - 0 1";

    [Theory]
    [InlineData(0, null, 50)]
    [InlineData(100, null, 59.1)]
    [InlineData(-100, null, 40.9)]
    [InlineData(null, 3, 100)]
    [InlineData(null, -3, 0)]
    public void ScoreFillsTheBarFromWhitesSide(int? centiPawns, int? mateIn, double expected)
    {
        var eval = new EngineEval(10, centiPawns, mateIn, new List<string>());

        Assert.Equal(expected, EvalBar.WhitePercent(eval, new Position(WhiteToMove, null)), 1);
    }

    [Theory]
    [InlineData(BlackToMove, "Qh7#", 100)] // white gave mate
    [InlineData(WhiteToMove, "Qh4#", 0)] // black gave mate
    [InlineData(BlackToMove, "Qg6", 50)] // stalemate
    public void GameOverShowsTheResult(string fen, string moveText, double expected)
    {
        Assert.Equal(expected, EvalBar.WhitePercent(null, new Position(fen, moveText)));
    }
}
