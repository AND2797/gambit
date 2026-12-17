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


public readonly record struct Piece(PieceType Type, PieceColour Colour);