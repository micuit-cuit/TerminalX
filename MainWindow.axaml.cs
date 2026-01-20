using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;
using System.Globalization;
using System.Collections.Generic;
using Avalonia.Controls.Documents;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Avalonia.Input;

namespace TerminalX;

/// <summary>
/// Structure représentant un vecteur 2D pour stocker des dimensions ou des positions
/// </summary>
struct vector2
{
    /// <summary>Coordonnée X</summary>
    public double x;
    /// <summary>Coordonnée Y</summary>
    public double y;
    
    /// <summary>
    /// Constructeur du vecteur 2D
    /// </summary>
    /// <param name="x">Coordonnée X</param>
    /// <param name="y">Coordonnée Y</param>
    public vector2(double x, double y)
    {
        this.x = x;
        this.y = y;
    }
}

/// <summary>
/// Structure représentant un caractère du terminal avec ses attributs de style et de couleur
/// </summary>
struct TerminalChar
{
    /// <summary>Le caractère à afficher</summary>
    public char Ch;
    /// <summary>Indique si le texte est en gras</summary>
    public bool Bold;
    /// <summary>Indique si le texte est souligné</summary>
    public bool Underline;
    /// <summary>Indique si le texte est en italique</summary>
    public bool Italic;
    /// <summary>Composante rouge de la couleur de premier plan (0-255)</summary>
    public byte FgR;
    /// <summary>Composante verte de la couleur de premier plan (0-255)</summary>
    public byte FgG;
    /// <summary>Composante bleue de la couleur de premier plan (0-255)</summary>
    public byte FgB;
    /// <summary>Composante rouge de la couleur de fond (0-255)</summary>
    public byte BgR;
    /// <summary>Composante verte de la couleur de fond (0-255)</summary>
    public byte BgG;
    /// <summary>Composante bleue de la couleur de fond (0-255)</summary>
    public byte BgB;
}

/// <summary>
/// Fenêtre principale de l'émulateur de terminal
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Bloc de texte pour afficher le contenu du terminal</summary>
    private TextBlock _textBlock;
    /// <summary>Visualiseur de défilement contenant le bloc de texte</summary>
    private ScrollViewer _scrollViewer;
    /// <summary>Taille de police par défaut</summary>
    private const int DefaultFontSize = 12;
    /// <summary>Famille de police par défaut</summary>
    private const string DefaultFontFamily = "Fira Code";
    /// <summary>Nombre de colonnes du terminal</summary>
    private int _cols = 80;
    /// <summary>Nombre de lignes du terminal</summary>
    private int _rows = 24;
    /// <summary>Assistant PTY pour la communication avec le processus shell</summary>
    private PtyHelper? _pty;
    /// <summary>Flux d'écriture pour les logs de débogage</summary>
    private StreamWriter? _debugLog;
    
    /// <summary>Buffer 2D pour stocker le contenu du terminal</summary>
    private TerminalChar[,] _buffer;
    /// <summary>Position verticale du curseur (0-indexé)</summary>
    private int _cursorRow = 0;
    /// <summary>Position horizontale du curseur (0-indexé)</summary>
    private int _cursorCol = 0;
    
    /// <summary>Indique si le style actuel est en gras</summary>
    private bool _isBlod = false;
    /// <summary>Indique si le style actuel est souligné</summary>
    private bool _isUnderline = false;
    /// <summary>Indique si le style actuel est en italique</summary>
    private bool _isItalic = false;
    /// <summary>Composante rouge de la couleur de premier plan actuelle</summary>
    private byte _fcolorR = 255;
    /// <summary>Composante verte de la couleur de premier plan actuelle</summary>
    private byte _fcolorG = 255;
    /// <summary>Composante bleue de la couleur de premier plan actuelle</summary>
    private byte _fcolorB = 255;
    /// <summary>Composante rouge de la couleur de fond actuelle</summary>
    private byte _bcolorR = 0;
    /// <summary>Composante verte de la couleur de fond actuelle</summary>
    private byte _bcolorG = 0;
    /// <summary>Composante bleue de la couleur de fond actuelle</summary>
    private byte _bcolorB = 0;
    
    /// <summary>
    /// Constructeur de la fenêtre principale du terminal
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        
        // Ouvrir le fichier de log pour le débogage seulement si --debug est passé
        if (Program.DebugMode)
        {
            _debugLog = new StreamWriter("terminal_debug.txt", false, Encoding.UTF8);
            _debugLog.AutoFlush = true;
        }
        
        // Initialiser le buffer 2D
        _buffer = new TerminalChar[_rows, _cols];
        InitializeBuffer();
        
        _textBlock = new TextBlock
        {
            FontFamily = DefaultFontFamily,
            FontSize = DefaultFontSize,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch,
            TextWrapping = TextWrapping.Wrap,
        };

        _scrollViewer = new ScrollViewer
        {
            Content = _textBlock,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
        };

        Content = _scrollViewer;

        this.SizeChanged += OnWindowSizeChanged;
        this.KeyDown += OnKeyDown;
        this.Width = 800;
        this.Height = 600;

        // Démarrer le PTY avec bash
        _pty = new PtyHelper();
        _pty.DataReceived += OnPtyDataReceived;
        _pty.Start(_cols, _rows);

        // Focus pour recevoir les événements clavier
        this.Loaded += (s, e) => this.Focus();
    }

    /// <summary>
    /// Initialise le buffer du terminal avec des caractères vides et les couleurs par défaut
    /// </summary>
    private void InitializeBuffer()
    {
        for (int row = 0; row < _rows; row++)
        {
            for (int col = 0; col < _cols; col++)
            {
                _buffer[row, col] = new TerminalChar
                {
                    Ch = ' ',
                    Bold = false,
                    Underline = false,
                    Italic = false,
                    FgR = 255, FgG = 255, FgB = 255,
                    BgR = 0, BgG = 0, BgB = 0
                };
            }
        }
    }

    /// <summary>
    /// Initialise les composants de l'interface utilisateur depuis XAML
    /// </summary>
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Gestionnaire d'événement appelé lorsque des données sont reçues du PTY
    /// </summary>
    /// <param name="sender">Source de l'événement</param>
    /// <param name="data">Données reçues du processus shell</param>
    private void OnPtyDataReceived(object? sender, string data)
    {
        _debugLog?.Write(data);
        
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            ProcessTerminalData(data);
            RenderBuffer();
            _scrollViewer?.ScrollToEnd();
        });
    }

    /// <summary>
    /// Gestionnaire d'événement pour les touches enfoncées, convertit les touches en séquences terminal
    /// </summary>
    /// <param name="sender">Source de l'événement</param>
    /// <param name="e">Arguments contenant les informations sur la touche pressée</param>
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        string? textToSend = null;

        switch (e.Key)
        {
            case Key.Enter:
                textToSend = "\n";
                break;
            case Key.Back:
                textToSend = "\x7f";
                break;
            case Key.Tab:
                textToSend = "\t";
                break;
            case Key.Up:
                textToSend = "\x1b[A";
                break;
            case Key.Down:
                textToSend = "\x1b[B";
                break;
            case Key.Right:
                textToSend = "\x1b[C";
                break;
            case Key.Left:
                textToSend = "\x1b[D";
                break;
            case Key.Home:
                textToSend = "\x1b[H";
                break;
            case Key.End:
                textToSend = "\x1b[F";
                break;
            case Key.Delete:
                textToSend = "\x1b[3~";
                break;
            case Key.PageUp:
                textToSend = "\x1b[5~";
                break;
            case Key.PageDown:
                textToSend = "\x1b[6~";
                break;
            default:
                if ((e.KeyModifiers & KeyModifiers.Control) != 0)
                {
                    if (e.Key == Key.C)
                    {
                        textToSend = "\x03";
                    }
                    else if (e.Key == Key.D)
                    {
                        textToSend = "\x04";
                    }
                    else if (e.Key == Key.Z)
                    {
                        textToSend = "\x1a";
                    }
                    else if (e.Key == Key.L)
                    {
                        textToSend = "\x0c";
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(e.KeySymbol))
                    {
                        textToSend = e.KeySymbol;
                    }
                    else
                    {
                        textToSend = e.KeySymbol;
                    }
                }
                break;
        }

        if (textToSend != null)
        {
            _pty.Write(textToSend);
            e.Handled = true;
        }
    }

    /// <summary>
    /// Calcule les dimensions d'un caractère pour une police donnée
    /// </summary>
    /// <param name="fontFamily">Nom de la famille de police</param>
    /// <param name="fontSize">Taille de la police en points</param>
    /// <returns>Vecteur contenant la hauteur (x) et la largeur (y) d'un caractère</returns>
    private vector2 calculateFontScale(string fontFamily, int fontSize)
    {
        var format = new Typeface(fontFamily);
        var glyphs = new FormattedText(
            "M",
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            format,
            fontSize,
            Brushes.Black
        );

        return new vector2(glyphs.Height, glyphs.Width);
    }

    /// <summary>
    /// Gestionnaire d'événement appelé lorsque la fenêtre est redimensionnée
    /// Recalcule les dimensions du terminal et redimensionne le buffer
    /// </summary>
    /// <param name="sender">Source de l'événement</param>
    /// <param name="e">Arguments contenant les nouvelles dimensions de la fenêtre</param>
    private void OnWindowSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        vector2 scale = computeTextScalingFactor(DefaultFontFamily, DefaultFontSize, e.NewSize.Width, e.NewSize.Height);
        int newCols = (int)Math.Floor(scale.x);
        int newRows = (int)Math.Floor(scale.y);
        
        if (newCols != _cols || newRows != _rows)
        {
            // Redimensionner le buffer
            var oldBuffer = _buffer;
            int oldRows = _rows;
            int oldCols = _cols;
            
            _cols = newCols;
            _rows = newRows;
            _buffer = new TerminalChar[_rows, _cols];
            InitializeBuffer();
            
            // Copier l'ancien contenu si possible
            if (oldBuffer != null)
            {
                int copyRows = Math.Min(oldRows, _rows);
                int copyCols = Math.Min(oldCols, _cols);
                for (int r = 0; r < copyRows; r++)
                {
                    for (int c = 0; c < copyCols; c++)
                    {
                        _buffer[r, c] = oldBuffer[r, c];
                    }
                }
            }
            
            _pty?.SetWindowSize(_cols, _rows);
            RenderBuffer();
        }
    }

    /// <summary>
    /// Calcule le nombre de colonnes et lignes qui peuvent tenir dans une fenêtre de taille donnée
    /// </summary>
    /// <param name="fontFamily">Nom de la famille de police</param>
    /// <param name="fontSize">Taille de la police en points</param>
    /// <param name="width">Largeur de la fenêtre en pixels</param>
    /// <param name="height">Hauteur de la fenêtre en pixels</param>
    /// <returns>Vecteur contenant le nombre de colonnes (x) et de lignes (y)</returns>
    private vector2 computeTextScalingFactor(string fontFamily, int fontSize, double width, double height)
    {
        vector2 scaleFactor = calculateFontScale(fontFamily, fontSize);
        double cols = width / scaleFactor.y;
        double rows = height / scaleFactor.x;

        Title = $"Terminal - {cols:F0}x{rows:F0}";
        return new vector2(cols, rows);
    }

    /// <summary>
    /// Détermine si un caractère marque la fin d'une séquence d'échappement ANSI
    /// </summary>
    /// <param name="c">Caractère à vérifier</param>
    /// <param name="codeType">Type de code d'échappement (CSI, OSC, DCS, PM, APC)</param>
    /// <returns>True si le caractère termine la séquence, false sinon</returns>
    private bool isEndOfEscapeCode(char c, string codeType)
    {
        if (codeType == "CSI")
        {
            // Les commandes CSI se terminent par une lettre (a-z, A-Z) ou un caractère entre @ et ~
            return (c >= '@' && c <= '~') || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
        }
        else if (codeType == "OSC" || codeType == "DCS" || codeType == "PM" || codeType == "APC")
        {
            // OSC, DCS, PM, APC se terminent par BEL (0x07), ST (ESC \), ou parfois juste backslash
            return c == '\x07' || c == '\x9c' || c == '\\';
        }
        return false;
    }

    /// <summary>
    /// Convertit un code de couleur ANSI 256 en couleur RGB
    /// </summary>
    /// <param name="n">Index de couleur ANSI (0-255)</param>
    /// <returns>Couleur RGB correspondante</returns>
    private static Color Ansi256ToRgb(int n)
    {
        if (n < 16)
        {
            Color[] baseColors =
            {
                Color.FromRgb(0,0,0), Color.FromRgb(128,0,0),
                Color.FromRgb(0,128,0), Color.FromRgb(128,128,0),
                Color.FromRgb(0,0,128), Color.FromRgb(128,0,128),
                Color.FromRgb(0,128,128), Color.FromRgb(192,192,192),
                Color.FromRgb(128,128,128), Color.FromRgb(255,0,0),
                Color.FromRgb(0,255,0), Color.FromRgb(255,255,0),
                Color.FromRgb(0,0,255), Color.FromRgb(255,0,255),
                Color.FromRgb(0,255,255), Color.FromRgb(255,255,255)
            };
            return baseColors[n];
        }

        if (n >= 16 && n <= 231)
        {
            int c = n - 16;
            int r = (c / 36) * 51;
            int g = ((c / 6) % 6) * 51;
            int b = (c % 6) * 51;
            return Color.FromRgb((byte)r, (byte)g, (byte)b);
        }

        int gray = 8 + (n - 232) * 10;
        return Color.FromRgb((byte)gray, (byte)gray, (byte)gray);
    }

    /// <summary>
    /// Traite les données reçues du terminal, incluant les caractères et les séquences d'échappement ANSI
    /// </summary>
    /// <param name="text">Texte à traiter</param>
    private void ProcessTerminalData(string text)
    {
        bool inEscapeCode = false;
        string ANSIscapeType = "";
        string escapeCode = "";

        foreach (var c in text)
        {
            if (inEscapeCode)
            {
                if (escapeCode == "" && c == '[')
                    ANSIscapeType = "CSI";
                else if (escapeCode == "" && c == ']')
                    ANSIscapeType = "OSC";
                else if (escapeCode == "" && c == 'P')
                    ANSIscapeType = "DCS";
                else if (escapeCode == "" && c == '^')
                    ANSIscapeType = "PM";
                else if (escapeCode == "" && c == '_')
                    ANSIscapeType = "APC";
                else
                {
                    escapeCode += c;
                    if (isEndOfEscapeCode(c, ANSIscapeType))
                    {
                        if (ANSIscapeType == "CSI")
                        {
                            HandleCSICode(escapeCode);
                        }
                        else if (ANSIscapeType == "OSC" || ANSIscapeType == "DCS" || ANSIscapeType == "PM" || ANSIscapeType == "APC")
                        {
                            _debugLog?.WriteLine($"\n[{ANSIscapeType} ignored: {escapeCode}]");
                        }
                        inEscapeCode = false;
                        escapeCode = "";
                        ANSIscapeType = "";
                    }
                }
                continue;
            }

            if (c == '\x1b')
            {
                inEscapeCode = true;
                escapeCode = "";
            }
            else if (c == '\r')
            {
                _cursorCol = 0;
            }
            else if (c == '\n')
            {
                _cursorRow++;
                if (_cursorRow >= _rows)
                {
                    ScrollBuffer();
                    _cursorRow = _rows - 1;
                }
            }
            else if (c == '\b')
            {
                if (_cursorCol > 0) _cursorCol--;
            }
            else if (c == '\t')
            {
                int spacesToAdd = 8 - (_cursorCol % 8);
                _cursorCol += spacesToAdd;
                if (_cursorCol >= _cols) _cursorCol = _cols - 1;
            }
            else
            {
                WriteChar(c);
            }
        }
    }

    /// <summary>
    /// Écrit un caractère dans le buffer à la position actuelle du curseur avec le style courant
    /// </summary>
    /// <param name="c">Caractère à écrire</param>
    private void WriteChar(char c)
    {
        if (_cursorRow >= 0 && _cursorRow < _rows && _cursorCol >= 0 && _cursorCol < _cols)
        {
            _buffer[_cursorRow, _cursorCol] = new TerminalChar
            {
                Ch = c,
                Bold = _isBlod,
                Underline = _isUnderline,
                Italic = _isItalic,
                FgR = _fcolorR, FgG = _fcolorG, FgB = _fcolorB,
                BgR = _bcolorR, BgG = _bcolorG, BgB = _bcolorB
            };
            _cursorCol++;
            if (_cursorCol >= _cols)
            {
                _cursorCol = 0;
                _cursorRow++;
                if (_cursorRow >= _rows)
                {
                    ScrollBuffer();
                    _cursorRow = _rows - 1;
                }
            }
        }
    }

    /// <summary>
    /// Fait défiler le buffer d'une ligne vers le haut (supprime la première ligne et ajoute une ligne vide à la fin)
    /// </summary>
    private void ScrollBuffer()
    {
        for (int r = 0; r < _rows - 1; r++)
        {
            for (int c = 0; c < _cols; c++)
            {
                _buffer[r, c] = _buffer[r + 1, c];
            }
        }
        for (int c = 0; c < _cols; c++)
        {
            _buffer[_rows - 1, c] = new TerminalChar
            {
                Ch = ' ',
                Bold = false,
                Underline = false,
                Italic = false,
                FgR = 255, FgG = 255, FgB = 255,
                BgR = 0, BgG = 0, BgB = 0
            };
        }
    }

    /// <summary>
    /// Traite une séquence CSI (Control Sequence Introducer) ANSI
    /// </summary>
    /// <param name="code">Code CSI à traiter (sans le préfixe ESC[)</param>
    private void HandleCSICode(string code)
    {
        string fullCode = code;
        string parameters = code.Substring(0, code.Length - 1);
        char command = code[code.Length - 1];
        
        _debugLog?.WriteLine($"\n[CSI Command: {fullCode}]");
        
        // Gérer les requêtes de capacité
        if (command == 'c' && string.IsNullOrEmpty(parameters))
        {
            _debugLog?.WriteLine("[Responding to DA1 with \\x1b[?1;0c]");
            _pty?.Write("\x1b[?1;0c");
            return;
        }
        
        if (command == 'n' && parameters == "6")
        {
            _debugLog?.WriteLine($"[Responding to CPR with \\x1b[{_cursorRow + 1};{_cursorCol + 1}R]");
            _pty?.Write($"\x1b[{_cursorRow + 1};{_cursorCol + 1}R");
            return;
        }
        
        // Supprimer les préfixes privés
        if (parameters.Length > 0 && (parameters[0] == '?' || parameters[0] == '>' || parameters[0] == '=' || parameters[0] == '<'))
        {
            char prefix = parameters[0];
            parameters = parameters.Substring(1);
            
            if (prefix == '>' && command == 'c')
            {
                _debugLog?.WriteLine("[Responding to DA2 with \\x1b[>0;0;0c]");
                _pty?.Write("\x1b[>0;0;0c");
                return;
            }
        }
        
        string[] paramList = string.IsNullOrEmpty(parameters) ? new string[] { } : parameters.Split(';');
        
        int GetParam(int index, int defaultValue = 1)
        {
            if (index >= paramList.Length || string.IsNullOrEmpty(paramList[index]))
                return defaultValue;
            if (int.TryParse(paramList[index], out int val))
                return val > 0 ? val : defaultValue;
            return defaultValue;
        }

        switch (command)
        {
            case 'm': // SGR - couleurs et styles
                for (int i = 0; i < paramList.Length; i++)
                {
                    if (string.IsNullOrEmpty(paramList[i]))
                    {
                        _isBlod = _isUnderline = _isItalic = false;
                        _fcolorR = _fcolorG = _fcolorB = 255;
                        _bcolorR = _bcolorG = _bcolorB = 0;
                        continue;
                    }
                    
                    if (!int.TryParse(paramList[i], out int codeVal))
                        continue;

                    switch (codeVal)
                    {
                        case 0:
                            _isBlod = _isUnderline = _isItalic = false;
                            _fcolorR = _fcolorG = _fcolorB = 255;
                            _bcolorR = _bcolorG = _bcolorB = 0;
                            break;
                        case 1: _isBlod = true; break;
                        case 3: _isItalic = true; break;
                        case 4: _isUnderline = true; break;
                        case >= 30 and <= 37:
                            var fg = Ansi256ToRgb(codeVal - 30);
                            _fcolorR = fg.R; _fcolorG = fg.G; _fcolorB = fg.B;
                            break;
                        case >= 40 and <= 47:
                            var bg = Ansi256ToRgb(codeVal - 40);
                            _bcolorR = bg.R; _bcolorG = bg.G; _bcolorB = bg.B;
                            break;
                        case >= 90 and <= 97:
                            fg = Ansi256ToRgb(codeVal - 90 + 8);
                            _fcolorR = fg.R; _fcolorG = fg.G; _fcolorB = fg.B;
                            break;
                        case >= 100 and <= 107:
                            bg = Ansi256ToRgb(codeVal - 100 + 8);
                            _bcolorR = bg.R; _bcolorG = bg.G; _bcolorB = bg.B;
                            break;
                        case 38:
                            if (i + 1 < paramList.Length && paramList[i + 1] == "5" && i + 2 < paramList.Length)
                            {
                                var c256 = Ansi256ToRgb(int.Parse(paramList[i + 2]));
                                _fcolorR = c256.R; _fcolorG = c256.G; _fcolorB = c256.B;
                                i += 2;
                            }
                            else if (i + 1 < paramList.Length && paramList[i + 1] == "2" && i + 4 < paramList.Length)
                            {
                                _fcolorR = (byte)int.Parse(paramList[i + 2]);
                                _fcolorG = (byte)int.Parse(paramList[i + 3]);
                                _fcolorB = (byte)int.Parse(paramList[i + 4]);
                                i += 4;
                            }
                            break;
                        case 48:
                            if (i + 1 < paramList.Length && paramList[i + 1] == "5" && i + 2 < paramList.Length)
                            {
                                var c256 = Ansi256ToRgb(int.Parse(paramList[i + 2]));
                                _bcolorR = c256.R; _bcolorG = c256.G; _bcolorB = c256.B;
                                i += 2;
                            }
                            else if (i + 1 < paramList.Length && paramList[i + 1] == "2" && i + 4 < paramList.Length)
                            {
                                _bcolorR = (byte)int.Parse(paramList[i + 2]);
                                _bcolorG = (byte)int.Parse(paramList[i + 3]);
                                _bcolorB = (byte)int.Parse(paramList[i + 4]);
                                i += 4;
                            }
                            break;
                    }
                }
                break;
            
            case 'A': // Cursor up
                _cursorRow -= GetParam(0);
                if (_cursorRow < 0) _cursorRow = 0;
                break;
            case 'B': // Cursor down
                _cursorRow += GetParam(0);
                if (_cursorRow >= _rows) _cursorRow = _rows - 1;
                break;
            case 'C': // Cursor forward
                _cursorCol += GetParam(0);
                if (_cursorCol >= _cols) _cursorCol = _cols - 1;
                break;
            case 'D': // Cursor back
                _cursorCol -= GetParam(0);
                if (_cursorCol < 0) _cursorCol = 0;
                break;
            case 'H': // Cursor position
            case 'f':
                _cursorRow = GetParam(0, 1) - 1;
                _cursorCol = GetParam(1, 1) - 1;
                if (_cursorRow < 0) _cursorRow = 0;
                if (_cursorRow >= _rows) _cursorRow = _rows - 1;
                if (_cursorCol < 0) _cursorCol = 0;
                if (_cursorCol >= _cols) _cursorCol = _cols - 1;
                break;
            case 'J': // Erase in display
                int jParam = GetParam(0, 0);
                if (jParam == 0)
                {
                    for (int c = _cursorCol; c < _cols; c++)
                        _buffer[_cursorRow, c] = new TerminalChar { Ch = ' ', FgR = 255, FgG = 255, FgB = 255, BgR = 0, BgG = 0, BgB = 0 };
                    for (int r = _cursorRow + 1; r < _rows; r++)
                        for (int c = 0; c < _cols; c++)
                            _buffer[r, c] = new TerminalChar { Ch = ' ', FgR = 255, FgG = 255, FgB = 255, BgR = 0, BgG = 0, BgB = 0 };
                }
                else if (jParam == 2)
                {
                    InitializeBuffer();
                }
                break;
            case 'K': // Erase in line
                int kParam = GetParam(0, 0);
                if (kParam == 0)
                {
                    for (int c = _cursorCol; c < _cols; c++)
                        _buffer[_cursorRow, c] = new TerminalChar { Ch = ' ', FgR = 255, FgG = 255, FgB = 255, BgR = 0, BgG = 0, BgB = 0 };
                }
                else if (kParam == 2)
                {
                    for (int c = 0; c < _cols; c++)
                        _buffer[_cursorRow, c] = new TerminalChar { Ch = ' ', FgR = 255, FgG = 255, FgB = 255, BgR = 0, BgG = 0, BgB = 0 };
                }
                break;
        }
    }

    /// <summary>
    /// Rend le buffer du terminal à l'écran en créant des runs de texte avec les styles appropriés
    /// </summary>
    private void RenderBuffer()
    {
        if (_textBlock.Inlines == null || _buffer == null) return;
        
        // Vérifier les dimensions
        int bufferRows = _buffer.GetLength(0);
        int bufferCols = _buffer.GetLength(1);
        
        if (bufferRows != _rows || bufferCols != _cols)
        {
            _debugLog?.WriteLine($"\n[ERROR: Buffer size mismatch! Buffer: {bufferRows}x{bufferCols}, Expected: {_rows}x{_cols}]");
            return;
        }
        
        _textBlock.Inlines.Clear();
        _textBlock.Background = Brushes.Black;
        
        for (int row = 0; row < _rows; row++)
        {
            int col = 0;
            while (col < _cols)
            {
                if (col >= _cols) break;
                
                var startChar = _buffer[row, col];
                int startCol = col;
                
                while (col < _cols &&
                       _buffer[row, col].Bold == startChar.Bold &&
                       _buffer[row, col].Underline == startChar.Underline &&
                       _buffer[row, col].Italic == startChar.Italic &&
                       _buffer[row, col].FgR == startChar.FgR &&
                       _buffer[row, col].FgG == startChar.FgG &&
                       _buffer[row, col].FgB == startChar.FgB &&
                       _buffer[row, col].BgR == startChar.BgR &&
                       _buffer[row, col].BgG == startChar.BgG &&
                       _buffer[row, col].BgB == startChar.BgB)
                {
                    col++;
                }
                
                string runText = "";
                for (int i = startCol; i < col; i++)
                {
                    runText += _buffer[row, i].Ch;
                }
                
                var run = new Run(runText)
                {
                    Foreground = new SolidColorBrush(Color.FromRgb(startChar.FgR, startChar.FgG, startChar.FgB)),
                    Background = new SolidColorBrush(Color.FromRgb(startChar.BgR, startChar.BgG, startChar.BgB)),
                    FontWeight = startChar.Bold ? FontWeight.Bold : FontWeight.Normal,
                    TextDecorations = startChar.Underline ? TextDecorations.Underline : null,
                    FontStyle = startChar.Italic ? FontStyle.Italic : FontStyle.Normal,
                };
                
                _textBlock.Inlines.Add(run);
            }
            
            if (row < _rows - 1)
            {
                _textBlock.Inlines.Add(new Run("\n"));
            }
        }
    }

    /// <summary>
    /// Gestionnaire appelé lors de la fermeture de la fenêtre, nettoie les ressources
    /// </summary>
    /// <param name="e">Arguments de l'événement</param>
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _debugLog?.Close();
        _debugLog?.Dispose();
        _pty?.Dispose();
    }
}
