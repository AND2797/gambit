namespace Gambit.Core;

public enum MoveLabel
{
    None,
    Inaccuracy,
    Mistake,
    Blunder
}

public record MoveReview(MoveLabel Label, PieceColour Mover, int CentiPawnLoss, double Accuracy);