namespace Gambit.Core.Tests;

public class UciParserTests
{
    [Fact]
    public void SimpleUciParserTest()
    {
        var eval =
            "info depth 15 seldepth 25 multipv 1 score cp 32 nodes 50786 nps 350248 hashfull 15 tbhits 0 time 145 pv e2e4 c7c5 b1c3 d7d6 g1f3 g8f6 d2d4 c5d4 f3d4 g7g6 h2h3 f8g7 c1e3 e8g8";
    }
}