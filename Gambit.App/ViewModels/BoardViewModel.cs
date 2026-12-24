using System.Collections.Generic;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public class BoardViewModel : ViewModelBase
{
    public IReadOnlyList<SquareViewModel> Squares { get; }

    public BoardViewModel(Board board)
    {
        var squares = new List<SquareViewModel>();
        for (var rank = 7; rank >= 0; rank--)
        {
            for (var file = 0; file < 8; file++)
            {
                var piece = board.GetPiece(new Square(file, rank));
                squares.Add(new SquareViewModel(IsLight(file, rank), piece));
            }
        }

        Squares = squares;
    }

    private static bool IsLight(int file, int rank) => (file + rank) % 2 == 1;
}
