namespace Gambit.Core;

public static class EvalBar
{
    public const double Even = 50;

    /// <summary>
    /// How much of the eval bar is white, from 0 to 100.
    /// A null eval means the game is over in this position.
    /// </summary>
    public static double WhitePercent(EngineEval? eval, Position position)
    {
        if (eval == null)
        {
            return GameOverPercent(position);
        }

        if (eval.MateIn != null)
        {
            return eval.MateIn > 0 ? 100 : 0;
        }

        return MoveReviewer.WhiteWinPerc(eval);
    }

    private static double GameOverPercent(Position position)
    {
        var isCheckmate = position.MoveText?.EndsWith('#') ?? false;
        if (!isCheckmate)
        {
            return Even;
        }

        // the side to move is the one that got mated
        var blackToMove = position.Fen.Split(' ')[1] == "b";
        return blackToMove ? 100 : 0;
    }
}
