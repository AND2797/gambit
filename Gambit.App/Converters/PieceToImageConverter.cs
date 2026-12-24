using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Gambit.Core;

namespace Gambit.App.Converters;

/// <summary>
/// Turns a piece into the path of its SVG. Returns null for an empty square.
/// </summary>
public class PieceToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not Piece piece)
        {
            return null;
        }

        var colour = piece.Colour == PieceColour.White ? "w" : "b";
        var type = piece.Type switch
        {
            PieceType.King => "K",
            PieceType.Queen => "Q",
            PieceType.Rook => "R",
            PieceType.Bishop => "B",
            PieceType.Knight => "N",
            PieceType.Pawn => "P",
            _ => throw new ArgumentOutOfRangeException(nameof(value), piece.Type, "Unknown piece type"),
        };

        return $"avares://Gambit.App/Assets/Pieces/{colour}{type}.svg";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
