using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MonAppAvalonia;

public class PtyHelper : IDisposable
{
    private Process? _process;
    private bool _disposed;
    private StreamWriter? _inputWriter;
    private readonly string _fifoPath;

    public event EventHandler<string>? DataReceived;

    public PtyHelper()
    {
        _fifoPath = Path.Combine(Path.GetTempPath(), $"terminal_{Guid.NewGuid()}.fifo");
    }

    public bool Start(int cols = 80, int rows = 24)
    {
        try
        {
            // Utiliser script pour créer un vrai PTY
            // script -qfc bash /dev/null démarre bash dans un PTY et envoie la sortie à stdout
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

            // Lire stdout et stderr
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

    public void SetWindowSize(int cols, int rows)
    {
        // Envoyer les variables d'environnement
        // Malheureusement, on ne peut pas vraiment changer la taille du terminal
        // après son démarrage avec cette approche
    }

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
