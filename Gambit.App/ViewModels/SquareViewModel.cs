using Gambit.Core;

namespace Gambit.App.ViewModels;

public class SquareViewModel : ViewModelBase
{
    public bool IsLight { get; }

    public Piece? Piece { get; }

    public SquareViewModel(bool isLight, Piece? piece)
    {
        IsLight = isLight;
        Piece = piece;
    }
}
