using CommunityToolkit.Mvvm.ComponentModel;
using Gambit.Core;

namespace Gambit.App.ViewModels;

public partial class MoveViewModel: ViewModelBase
{
   [ObservableProperty]
   public partial Position Position { get; set; }
   
   [ObservableProperty]
   public partial MoveLabel? Label { get; set; }
   
   [ObservableProperty]
   public partial string? Marker { get; set; }

   public MoveViewModel(Position position)
   {
      Position = position;
   }
}