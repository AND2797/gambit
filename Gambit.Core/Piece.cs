namespace Gambit.Core;

public enum PieceType
{
    Pawn,
    Knight,
    Bishop,
    Rook,
    King,
    Queen
}

public enum PieceColour
{
    Black,
    White
}

public class Piece
{
    public PieceType Type { get; }
    public PieceColour Colour { get; }

    public Piece(PieceType type, PieceColour colour)
    {
        Type = type;
        Colour = colour;
    }
}