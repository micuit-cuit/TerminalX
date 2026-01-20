using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace TerminalX;

/// <summary>
/// Classe helper pour gérer la communication avec un pseudo-terminal (PTY)
/// </summary>
public class PtyHelper : IDisposable
{
    /// <summary>Processus du pseudo-terminal</summary>
    private Process? _process;
    /// <summary>Indique si l'objet a été disposé</summary>
    private bool _disposed;
    /// <summary>Flux d'écriture pour envoyer des données au PTY</summary>
    private StreamWriter? _inputWriter;
    /// <summary>Chemin du fichier FIFO temporaire</summary>
    private readonly string _fifoPath;

    /// <summary>
    /// Événement déclenché lorsque des données sont reçues du PTY
    /// </summary>
    public event EventHandler<string>? DataReceived;

    /// <summary>
    /// Initialise une nouvelle instance de PtyHelper
    /// Crée un chemin unique pour le fichier FIFO temporaire
    /// </summary>
    public PtyHelper()
    {
        _fifoPath = Path.Combine(Path.GetTempPath(), $"terminal_{Guid.NewGuid()}.fifo");
    }

    /// <summary>
    /// Démarre le pseudo-terminal avec les dimensions spécifiées
    /// Utilise la commande 'script' pour créer un vrai PTY avec bash
    /// </summary>
    /// <param name="cols">Nombre de colonnes du terminal (par défaut 80)</param>
    /// <param name="rows">Nombre de lignes du terminal (par défaut 24)</param>
    /// <returns>True si le démarrage a réussi, false sinon</returns>
    public bool Start(int cols = 80, int rows = 24)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "/usr/bin/script",
                Arguments = "-qfc bash /dev/null",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                Environment =
                {
                    ["TERM"] = "xterm-256color",
                    ["COLUMNS"] = cols.ToString(),
                    ["LINES"] = rows.ToString()
                }
            };

            _process = Process.Start(startInfo);
            if (_process == null)
            {
                Console.WriteLine("Échec du démarrage de script");
                return false;
            }

            _inputWriter = _process.StandardInput;
            _inputWriter.AutoFlush = true;

            Console.WriteLine($"Terminal démarré avec PID: {_process.Id}");

            Task.Run(() => ReadStream(_process.StandardOutput));
            Task.Run(() => ReadStream(_process.StandardError));

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur au démarrage: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Lit de manière asynchrone les données d'un flux et déclenche l'événement DataReceived
    /// </summary>
    /// <param name="reader">Flux de lecture à surveiller</param>
    private async Task ReadStream(StreamReader reader)
    {
        char[] buffer = new char[4096];
        try
        {
            while (!_disposed)
            {
                int count = await reader.ReadAsync(buffer, 0, buffer.Length);
                if (count > 0)
                {
                    string data = new string(buffer, 0, count);
                    DataReceived?.Invoke(this, data);
                }
                else
                {
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            if (!_disposed)
            {
                Console.WriteLine($"Erreur de lecture: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Tente de modifier la taille de la fenêtre du terminal
    /// Note: Avec l'approche actuelle utilisant 'script', la modification de taille après démarrage n'est pas supportée
    /// </summary>
    /// <param name="cols">Nouveau nombre de colonnes</param>
    /// <param name="rows">Nouveau nombre de lignes</param>
    public void SetWindowSize(int cols, int rows)
    {
    }

    /// <summary>
    /// Envoie des données au pseudo-terminal
    /// </summary>
    /// <param name="data">Données à envoyer (texte ou séquences de contrôle)</param>
    public void Write(string data)
    {
        try
        {
            _inputWriter?.Write(data);
            _inputWriter?.Flush();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur d'écriture: {ex.Message}");
        }
    }

    /// <summary>
    /// Libère les ressources utilisées par le PtyHelper
    /// Termine le processus du terminal et supprime les fichiers temporaires
    /// </summary>
    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            
            try
            {
                _inputWriter?.Close();
                
                if (_process != null && !_process.HasExited)
                {
                    _process.Kill();
                    _process.WaitForExit(1000);
                }
                
                _process?.Dispose();
            }
            catch { }
            
            try
            {
                if (File.Exists(_fifoPath))
                {
                    File.Delete(_fifoPath);
                }
            }
            catch { }
        }
    }
}
