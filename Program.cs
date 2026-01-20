using Avalonia;
using System;

namespace TerminalX;

/// <summary>
/// Classe principale du programme contenant le point d'entrée de l'application
/// </summary>
class Program
{
    /// <summary>
    /// Indique si le mode débogage est activé
    /// </summary>
    public static bool DebugMode { get; private set; } = false;
    
    /// <summary>
    /// Point d'entrée de l'application
    /// Analyse les arguments de ligne de commande et démarre l'application Avalonia
    /// </summary>
    /// <param name="args">Arguments de ligne de commande (--debug ou -d pour activer le mode débogage)</param>
    [STAThread]
    public static void Main(string[] args)
    {
        foreach (var arg in args)
        {
            if (arg == "--debug" || arg == "-d")
            {
                DebugMode = true;
                break;
            }
        }
        
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>
    /// Configure et construit l'application Avalonia avec les paramètres par défaut
    /// </summary>
    /// <returns>Instance configurée d'AppBuilder</returns>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
