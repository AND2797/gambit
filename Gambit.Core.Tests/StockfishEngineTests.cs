namespace Gambit.Core.Tests;

/// <summary>
/// These run the real Stockfish, so it has to be installed.
/// To skip them: dotnet test --filter Category!=Engine
/// </summary>
[Trait("Category", "Engine")]
public class StockfishEngineTests
{
    private const int Depth = 8;

    [Theory]
    [InlineData("6k1/5ppp/8/8/8/8/5PPP/R5K1 w - - 0 1", 1, "a1a8")] // white mates
    [InlineData("r5k1/5ppp/8/8/8/8/5PPP/6K1 b - - 0 1", -1, "a8a1")] // black mates
    public async Task MateIsFromWhitesSide(string fen, int expectedMateIn, string expectedMove)
    {
        using var engine = new StockfishEngine();
        await engine.StartUciAsync();

        var eval = await engine.AnalyseAsync(fen, Depth);

        Assert.NotNull(eval);
        Assert.Equal(expectedMateIn, eval.MateIn);
        Assert.Equal(expectedMove, eval.BestLines[0]);
    }

    [Theory]
    [InlineData("w")]
    [InlineData("b")]
    public async Task CentiPawnsAreFromWhitesSide(string sideToMove)
    {
        using var engine = new StockfishEngine();
        await engine.StartUciAsync();

        // starting position without black's knights, so white is better whoever moves
        var eval = await engine.AnalyseAsync(
            $"r1bqkb1r/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR {sideToMove} KQkq - 0 1", Depth);

        Assert.NotNull(eval);
        Assert.True(eval.CentiPawns > 0, $"expected a positive score, got {eval}");
    }

    [Fact]
    public async Task AnalyseGameReturnsOneEvalPerPosition()
    {
        using var engine = new StockfishEngine();
        await engine.StartUciAsync();
        var positions = PgnParser.ParsePgn("1. f3 e5 2. g4 Qh4#");

        var evals = await new GameAnalyser(engine).AnalyseGameAsync(positions, Depth);

        Assert.Equal(positions.Count, evals.Count);
        Assert.All(evals.SkipLast(1), Assert.NotNull);
        Assert.Null(evals[^1]); // checkmate, nothing left to analyse
    }
}

public class StockfishEngineDisposeTests
{
    [Fact]
    public void DisposeBeforeStartDoesNotThrow()
    {
        var engine = new StockfishEngine();

        engine.Dispose();
    }
}
