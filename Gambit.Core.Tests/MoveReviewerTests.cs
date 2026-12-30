namespace Gambit.Core.Tests;

public class MoveReviewerTests
{
    [Theory]
    [InlineData(0, null, 50)]
    [InlineData(100, null, 59.1)]
    [InlineData(-100, null, 40.9)]
    [InlineData(1000, null, 97.5)]
    [InlineData(5000, null, 97.5)] // capped at 1000
    [InlineData(-5000, null, 2.5)]
    [InlineData(null, 3, 97.5)] // mate counts as 1000
    [InlineData(null, -3, 2.5)]
    public void WhiteWinPercMatchesLichess(int? centiPawns, int? mateIn, double expected)
    {
        var eval = new EngineEval(10, centiPawns, mateIn, new List<string>());

        Assert.Equal(expected, MoveReviewer.WhiteWinPerc(eval), 1);
    }

    [Theory]
    [InlineData(PieceColour.White, 50, -300, 29.7)]
    [InlineData(PieceColour.Black, -50, 300, 29.7)]
    [InlineData(PieceColour.White, 20, 40, 0)] // score went up for the player who moved
    [InlineData(PieceColour.Black, 40, 20, 0)]
    public void WinPercLostIsFromTheMoversSide(PieceColour mover, int before, int after, double expected)
    {
        var evalBefore = new EngineEval(10, before, null, new List<string>());
        var evalAfter = new EngineEval(10, after, null, new List<string>());

        Assert.Equal(expected, MoveReviewer.WinPercLost(evalBefore, evalAfter, mover), 1);
    }

    [Theory]
    [InlineData(0, MoveLabel.None)]
    [InlineData(4.9, MoveLabel.None)]
    [InlineData(5, MoveLabel.Inaccuracy)]
    [InlineData(9.9, MoveLabel.Inaccuracy)]
    [InlineData(10, MoveLabel.Mistake)]
    [InlineData(14.9, MoveLabel.Mistake)]
    [InlineData(15, MoveLabel.Blunder)]
    [InlineData(50, MoveLabel.Blunder)]
    public void GetLabelUsesLichessLimits(double winPercLost, MoveLabel expected)
    {
        Assert.Equal(expected, MoveReviewer.GetLabel(winPercLost));
    }

    [Theory]
    [InlineData(PieceColour.White, 900, 700, 200)]
    [InlineData(PieceColour.Black, -50, 300, 350)]
    [InlineData(PieceColour.White, 20, 40, 0)] // score went up for the player who moved
    [InlineData(PieceColour.Black, 40, 20, 0)]
    [InlineData(PieceColour.White, 1500, 1200, 0)] // both are capped at 1000
    public void CentiPawnLossIsFromTheMoversSide(PieceColour mover, int before, int after, int expected)
    {
        var evalBefore = new EngineEval(10, before, null, new List<string>());
        var evalAfter = new EngineEval(10, after, null, new List<string>());

        Assert.Equal(expected, MoveReviewer.CentiPawnLoss(evalBefore, evalAfter, mover));
    }

    [Fact]
    public void CentiPawnLossCountsMateAsTheCap()
    {
        var mateForWhite = new EngineEval(10, null, 3, new List<string>());
        var whiteIsBetter = new EngineEval(10, 400, null, new List<string>());

        Assert.Equal(600, MoveReviewer.CentiPawnLoss(mateForWhite, whiteIsBetter, PieceColour.White));
    }
}
