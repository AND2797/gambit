namespace Gambit.Core.Tests;

public class UciParserTests
{
    [Fact]
    public void SimpleUciParserTest()
    {
        var eval = UciParser.Parse(
            "info depth 15 seldepth 25 multipv 1 score cp 32 nodes 50786 nps 350248 hashfull 15 tbhits 0 time 145 pv e2e4 c7c5 b1c3");

        Assert.NotNull(eval);
        Assert.Equal(15, eval.Depth);
        Assert.Equal(32, eval.CentiPawns);
        Assert.Null(eval.MateIn);
        Assert.Equal(new[] { "e2e4", "c7c5", "b1c3" }, eval.BestLines);
    }

    [Theory]
    [InlineData("info depth 10 score cp -120 pv e7e5", -120, null)]
    [InlineData("info depth 10 score mate 3 pv d1h5", null, 3)]
    [InlineData("info depth 10 score mate -2 pv g8h8", null, -2)]
    public void ParsesScore(string line, int? centiPawns, int? mateIn)
    {
        var eval = UciParser.Parse(line);

        Assert.NotNull(eval);
        Assert.Equal(centiPawns, eval.CentiPawns);
        Assert.Equal(mateIn, eval.MateIn);
    }

    [Theory]
    [InlineData("")]
    [InlineData("readyok")]
    [InlineData("bestmove e2e4 ponder c7c5")]
    [InlineData("info string NNUE evaluation enabled")]
    [InlineData("info depth 12 currmove e2e4 currmovenumber 1")]
    [InlineData("info depth 0 score mate 0")] // position is already checkmate
    [InlineData("info depth 20 score cp 40 lowerbound nodes 100 pv e2e4")]
    public void ReturnsNullForLinesWithoutAFinalScore(string line)
    {
        Assert.Null(UciParser.Parse(line));
    }
}
