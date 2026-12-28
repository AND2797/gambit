using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Gambit.App.ViewModels;
using Gambit.App.Views;
using Gambit.Core;

namespace Gambit.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var engine = new StockfishEngine();
        var analyser = new GameAnalyser(engine);
        var mvm = new MainViewModel(engine, analyser);
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow
            {
                DataContext = mvm
            };
            window.Opened += async (_, _) => await mvm.InitializeAsync();
            desktop.Exit += (_, _) => mvm.Dispose();
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}