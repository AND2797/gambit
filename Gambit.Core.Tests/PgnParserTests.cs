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
}
