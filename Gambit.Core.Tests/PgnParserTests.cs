namespace Gambit.Core.Tests;

public class PgnParserTests
{
    private const string StartingFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";
    private const string FenAfterNf3 = "rnbqkbnr/pppp1ppp/8/4p3/4P3/5N2/PPPP1PPP/RNBQKB1R b KQkq - 1 2";

    private const string GameWithHeaders = """
        [White "Alice"]
        [Black "Bob"]

        1. e4 e5 2. Nf3 1-0

        """;

    [Theory]
    [InlineData("1. e4 e5 2. Nf3")]
    [InlineData(GameWithHeaders)]
    public void ValidPgnReturnsEveryPosition(string pgn)
    {
        var positions = PgnParser.ParsePgn(pgn);

        Assert.Equal(new[] { null, "e4", "e5", "Nf3" }, positions.Select(p => p.MoveText));
        Assert.Equal(StartingFen, positions[0].Fen);
        Assert.Equal(FenAfterNf3, positions[^1].Fen);
    }

    [Theory]
    [InlineData("")]
    [InlineData("hello world")]
    [InlineData("1. e4 e5 2. Ke3")] // illegal move
    [InlineData(GameWithHeaders + GameWithHeaders)] // two games pasted together
    public void InvalidPgnReturnsNoPositions(string pgn)
    {
        Assert.Empty(PgnParser.ParsePgn(pgn));
    }

    [Theory]
    [InlineData("1. e4 e5 2. Nf3 Nc6 3. Bc4 Bc5 4. O-O", "O-O",
        "r1bqk1nr/pppp1ppp/2n5/2b1p3/2B1P3/5N2/PPPP1PPP/RNBQ1RK1")]
    [InlineData("1. e4 a6 2. e5 d5 3. exd6", "exd6", // en passant
        "rnbqkbnr/1pp1pppp/p2P4/8/8/8/PPPP1PPP/RNBQKBNR")]
    [InlineData("1. e4 d5 2. exd5 c6 3. dxc6 Nf6 4. cxb7 Nbd7 5. bxa8=Q", "bxa8=Q",
        "Q1bqkb1r/p2npppp/5n2/8/8/8/PPPP1PPP/RNBQKBNR")]
    [InlineData("1. f3 e5 2. g4 Qh4#", "Qh4#",
        "rnb1kbnr/pppp1ppp/8/4p3/6Pq/5P2/PPPPP2P/RNBQKBNR")]
    public void SpecialMovesGiveTheRightPosition(string pgn, string expectedMove, string expectedPieces)
    {
        var last = PgnParser.ParsePgn(pgn)[^1];

        Assert.Equal(expectedMove, last.MoveText);
        Assert.Equal(expectedPieces, last.Fen.Split(' ')[0]);
    }

    [Fact]
    public void LichessEvalsAndClocksAreIgnored()
    {
        var positions = PgnParser.ParsePgn(
            "1. e4 { [%eval 0.18] [%clk 0:10:00] } 1... e5 { [%eval 0.25] [%clk 0:09:58] } 2. Nf3 { [%eval 0.2] } *");

        Assert.Equal(new[] { null, "e4", "e5", "Nf3" }, positions.Select(p => p.MoveText));
    }

    [Fact]
    public void AnnotationMarksAndVariationsAreIgnored()
    {
        var positions = PgnParser.ParsePgn("1. e4 e5?! { Inaccuracy. } (1... c5 2. Nf3) 2. Nf3 *");

        Assert.Equal(new[] { null, "e4", "e5", "Nf3" }, positions.Select(p => p.MoveText));
    }
}
