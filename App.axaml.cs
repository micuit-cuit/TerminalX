using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace TerminalX;

/// <summary>
/// Classe principale de l'application TerminalX
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Initialise les composants de l'application en chargeant les ressources XAML
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Appelé lorsque l'initialisation du framework est terminée
    /// Configure la fenêtre principale pour les applications desktop
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}