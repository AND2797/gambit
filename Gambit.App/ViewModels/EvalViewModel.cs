using System.Globalization;
using System.Linq;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public class EvalViewModel : ViewModelBase
{
    private const int MaxLineMoves = 5;

    public EngineEval? Before { get; }

    public EngineEval? Current { get; }

    public string EvalText { get; }

    public string LabelText { get; }

    public string? BetterText { get; }

    public string? ThenText { get; }

    public EvalViewModel(EngineEval? before, EngineEval? current, MoveReview? review)
    {
        Before = before;
        Current = current;
        EvalText = FormatScore(current);

        var hasLabel = review != null && review.Label != MoveLabel.None;
        LabelText = hasLabel ? review!.Label.ToString() : "";

        // only suggest a better move when the played one was marked
        if (hasLabel && before != null)
        {
            BetterText = before.BestLines.FirstOrDefault();
        }

        if (current != null)
        {
            ThenText = string.Join(" ", current.BestLines.Take(MaxLineMoves));
        }
    }

    private static string FormatScore(EngineEval? eval)
    {
        if (eval == null)
        {
            return "GAME END";
        }

        if (eval.MateIn != null)
        {
            return $"#{eval.MateIn}";
        }

        return (eval.CentiPawns / 100.0)?.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) ?? "";
    }
    
}