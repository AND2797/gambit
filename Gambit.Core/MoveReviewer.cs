namespace Gambit.Core;

public static class MoveReviewer
{
    private const int MaxCentiPawns = 1000;

    private static int CappedCentiPawns(EngineEval eval)
    {
        if (eval.MateIn != null)
        {
            return eval.MateIn > 0 ? MaxCentiPawns : -MaxCentiPawns;
        }

        return Math.Clamp(eval.CentiPawns!.Value, -MaxCentiPawns, MaxCentiPawns);
    }

    public static double Accuracy(double lost)
    {
        return Math.Clamp(103.1668 * Math.Exp(-0.04354 * lost) - 3.1669 + 1, 0, 100);
    }

    public static int CentiPawnLoss(EngineEval before, EngineEval after, PieceColour mover)
    {
        var centiPawnsBefore = CappedCentiPawns(before);
        var centiPawnsAfter = CappedCentiPawns(after);
        int loss;
        if (mover == PieceColour.White)
        {
            loss = centiPawnsBefore - centiPawnsAfter;
        }
        else
        {
            loss = centiPawnsAfter - centiPawnsBefore;
        }

        return Math.Max(0, loss);
    }

    public static double WhiteWinPerc(EngineEval eval)
    {
        var centiPawns = CappedCentiPawns(eval);

        return 50 + 50 * (2 / (1 + Math.Exp(-0.00368208 * centiPawns)) - 1);
    }

    public static double WinPercLost(EngineEval before, EngineEval after, PieceColour mover)
    {
        var winPercBefore = WhiteWinPerc(before);
        var winPercAfter = WhiteWinPerc(after);
        double diff;
        if (mover == PieceColour.White)
        {
            diff = winPercBefore - winPercAfter;
        }
        else
        {
            diff = winPercAfter - winPercBefore;
        }

        return Math.Max(0, diff);
    }

    public static MoveLabel GetLabel(double winPercLost)
    {
        if (winPercLost >= 15)
        {
            return MoveLabel.Blunder;
        }
        if(winPercLost >= 10)
        {
            return MoveLabel.Mistake;
        }
        if (winPercLost >= 5)
        {
            return MoveLabel.Inaccuracy;
        }
        
        return MoveLabel.None;
    }
}
