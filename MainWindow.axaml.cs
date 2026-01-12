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

namespace MonAppAvalonia;

struct vector2
{
    public double x;
    public double y;
    public vector2(double x, double y)
    {
        this.x = x;
        this.y = y;
    }
}

public partial class MainWindow : Window
{
    private TextBlock _textBlock;
    private ScrollViewer _scrollViewer;
    private const int DefaultFontSize = 12;
    private const string DefaultFontFamily = "Fira Code";
    private int _cols = 80;
    private int _rows = 24;
    private PtyHelper? _pty;
    private StreamWriter? _debugLog;
    
    public MainWindow()
    {
        InitializeComponent();
        
        // Ouvrir le fichier de log pour le débogage
        _debugLog = new StreamWriter("terminal_debug.txt", false, Encoding.UTF8);
        _debugLog.AutoFlush = true;
        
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

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnPtyDataReceived(object? sender, string data)
    {
        // Logger les données brutes pour le débogage
        if (_debugLog != null)
        {
            _debugLog.Write(data);
            
            // Logger aussi les codes ANSI en format lisible
            foreach (char c in data)
            {
                if (c == '\x1b')
                    _debugLog.Write("[ESC]");
                else if (c == '\r')
                    _debugLog.Write("[CR]");
                else if (c == '\n')
                    _debugLog.Write("[LF]\n");
                else if (c == '\b')
                    _debugLog.Write("[BS]");
                else if (c == '\t')
                    _debugLog.Write("[TAB]");
                else if (c < 32)
                    _debugLog.Write($"[0x{(int)c:X2}]");
            }
        }
        
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            UpdateTextBlockContent(data, this.Bounds.Width, this.Bounds.Height);
            _scrollViewer?.ScrollToEnd();
        });
    }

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

    private void OnWindowSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        vector2 scale = computeTextScalingFactor(DefaultFontFamily, DefaultFontSize, e.NewSize.Width, e.NewSize.Height);
        int newCols = (int)Math.Floor(scale.x);
        int newRows = (int)Math.Floor(scale.y);
        
        if (newCols != _cols || newRows != _rows)
        {
            _cols = newCols;
            _rows = newRows;
            _pty?.SetWindowSize(_cols, _rows);
        }
    }

    private vector2 computeTextScalingFactor(string fontFamily, int fontSize, double width, double height)
    {
        vector2 scaleFactor = calculateFontScale(fontFamily, fontSize);
        double cols = width / scaleFactor.y;
        double rows = height / scaleFactor.x;

        Title = $"Terminal - {cols:F0}x{rows:F0}";
        return new vector2(cols, rows);
    }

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

    private void UpdateTextBlockContent(string text, double width, double height)
    {
        if (_textBlock.Inlines == null) return;
        
        _textBlock.Background = Brushes.Black;

        bool inEscapeCode = false;
        string ANSIscapeType = "";
        string escapeCode = "";
        bool isBlod = false, isUnderline = false, isItalic = false;
        int FcolorR = 255, FcolorG = 255, FcolorB = 255;
        int BcolorR = 0, BcolorG = 0, BcolorB = 0;
        string buffer = "";

        void FlushBuffer()
        {
            if (buffer.Length > 0)
            {
                var run = new Run(buffer)
                {
                    Foreground = new SolidColorBrush(Color.FromRgb((byte)FcolorR, (byte)FcolorG, (byte)FcolorB)),
                    Background = new SolidColorBrush(Color.FromRgb((byte)BcolorR, (byte)BcolorG, (byte)BcolorB)),
                    FontWeight = isBlod ? FontWeight.Bold : FontWeight.Normal,
                    TextDecorations = isUnderline ? TextDecorations.Underline : null,
                    FontStyle = isItalic ? FontStyle.Italic : FontStyle.Normal,
                };
                
                if (_textBlock.Inlines != null)
                {
                    _textBlock.Inlines.Add(run);
                }
                buffer = "";
            }
        }

        foreach (var c in text)
        {
            if (inEscapeCode)
            {
                if (escapeCode == "" && c == '[')
                    ANSIscapeType = "CSI";
                else if (escapeCode == "" && c == ']')
                    ANSIscapeType = "OSC";
                else if (escapeCode == "" && c == 'P')
                    ANSIscapeType = "DCS";  // Device Control String
                else if (escapeCode == "" && c == '^')
                    ANSIscapeType = "PM";   // Privacy Message
                else if (escapeCode == "" && c == '_')
                    ANSIscapeType = "APC";  // Application Program Command
                else
                {
                    escapeCode += c;
                    if (isEndOfEscapeCode(c, ANSIscapeType))
                    {
                        if (ANSIscapeType == "CSI")
                        {
                            string fullCode = escapeCode;
                            string parameters = escapeCode.Substring(0, escapeCode.Length - 1);
                            string command = escapeCode[escapeCode.Length - 1].ToString();
                            
                            // Logger la requête CSI pour debug
                            _debugLog?.WriteLine($"\n[CSI Command: {fullCode}]");
                            
                            // Gérer les requêtes de capacité du terminal (Device Attributes)
                            if (command == "c")
                            {
                                _debugLog?.WriteLine("[Responding to DA1 with \\x1b[?1;0c]");
                                // Primary Device Attributes (DA1)
                                // Répondre comme VT100
                                _pty?.Write("\x1b[?1;0c");
                                inEscapeCode = false;
                                escapeCode = "";
                                ANSIscapeType = "";
                                continue;
                            }
                            
                            // Cursor Position Report
                            if (command == "n" && parameters == "6")
                            {
                                _debugLog?.WriteLine("[Responding to CPR with \\x1b[1;1R]");
                                // Répondre avec position 1,1 (row, col)
                                _pty?.Write("\x1b[1;1R");
                                inEscapeCode = false;
                                escapeCode = "";
                                ANSIscapeType = "";
                                continue;
                            }
                            
                            // Supprimer les préfixes privés (?, >, =, etc.)
                            bool hasPrefix = false;
                            if (parameters.Length > 0 && (parameters[0] == '?' || parameters[0] == '>' || parameters[0] == '=' || parameters[0] == '<'))
                            {
                                hasPrefix = true;
                                char prefix = parameters[0];
                                parameters = parameters.Substring(1);
                                
                                // Gérer les requêtes avec préfixes
                                if (prefix == '>' && command == "c")
                                {
                                    _debugLog?.WriteLine("[Responding to DA2 with \\x1b[>0;0;0c]");
                                    // Secondary Device Attributes (DA2)
                                    _pty?.Write("\x1b[>0;0;0c");
                                    inEscapeCode = false;
                                    escapeCode = "";
                                    ANSIscapeType = "";
                                    continue;
                                }
                            }
                            
                            string[] paramList = parameters.Split(';');

                            if (command == "m")
                            {
                                for (int i = 0; i < paramList.Length; i++)
                                {
                                    if (string.IsNullOrEmpty(paramList[i]))
                                    {
                                        FlushBuffer();
                                        isBlod = isUnderline = isItalic = false;
                                        FcolorR = FcolorG = FcolorB = 255;
                                        BcolorR = BcolorG = BcolorB = 0;
                                        continue;
                                    }
                                    
                                    if (!int.TryParse(paramList[i], out int code))
                                    {
                                        continue;
                                    }

                                    switch (code)
                                    {
                                        case 0:
                                            FlushBuffer();
                                            isBlod = isUnderline = isItalic = false;
                                            FcolorR = FcolorG = FcolorB = 255;
                                            BcolorR = BcolorG = BcolorB = 0;
                                            break;
                                        case 1: FlushBuffer(); isBlod = true; break;
                                        case 3: FlushBuffer(); isItalic = true; break;
                                        case 4: FlushBuffer(); isUnderline = true; break;
                                        case >= 30 and <= 37:
                                            FlushBuffer();
                                            var fg = Ansi256ToRgb(code - 30);
                                            FcolorR = fg.R; FcolorG = fg.G; FcolorB = fg.B;
                                            break;
                                        case >= 40 and <= 47:
                                            FlushBuffer();
                                            var bg = Ansi256ToRgb(code - 40);
                                            BcolorR = bg.R; BcolorG = bg.G; BcolorB = bg.B;
                                            break;
                                        case >= 90 and <= 97:
                                            FlushBuffer();
                                            fg = Ansi256ToRgb(code - 90 + 8);
                                            FcolorR = fg.R; FcolorG = fg.G; FcolorB = fg.B;
                                            break;
                                        case >= 100 and <= 107:
                                            FlushBuffer();
                                            bg = Ansi256ToRgb(code - 100 + 8);
                                            BcolorR = bg.R; BcolorG = bg.G; BcolorB = bg.B;
                                            break;
                                        case 38:
                                            FlushBuffer();
                                            if (i + 1 < paramList.Length && paramList[i + 1] == "5" && i + 2 < paramList.Length)
                                            {
                                                var c256 = Ansi256ToRgb(int.Parse(paramList[i + 2]));
                                                FcolorR = c256.R; FcolorG = c256.G; FcolorB = c256.B;
                                                i += 2;
                                            }
                                            else if (i + 1 < paramList.Length && paramList[i + 1] == "2" && i + 4 < paramList.Length)
                                            {
                                                FcolorR = int.Parse(paramList[i + 2]);
                                                FcolorG = int.Parse(paramList[i + 3]);
                                                FcolorB = int.Parse(paramList[i + 4]);
                                                i += 4;
                                            }
                                            break;
                                        case 48:
                                            FlushBuffer();
                                            if (i + 1 < paramList.Length && paramList[i + 1] == "5" && i + 2 < paramList.Length)
                                            {
                                                var c256 = Ansi256ToRgb(int.Parse(paramList[i + 2]));
                                                BcolorR = c256.R; BcolorG = c256.G; BcolorB = c256.B;
                                                i += 2;
                                            }
                                            else if (i + 1 < paramList.Length && paramList[i + 1] == "2" && i + 4 < paramList.Length)
                                            {
                                                BcolorR = int.Parse(paramList[i + 2]);
                                                BcolorG = int.Parse(paramList[i + 3]);
                                                BcolorB = int.Parse(paramList[i + 4]);
                                                i += 4;
                                            }
                                            break;
                                    }
                                }
                            }
                        }
                        else if (ANSIscapeType == "OSC" || ANSIscapeType == "DCS" || ANSIscapeType == "PM" || ANSIscapeType == "APC")
                        {
                            // Ignorer les séquences OSC/DCS/PM/APC pour l'instant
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
                FlushBuffer();
                inEscapeCode = true;
                escapeCode = "";
            }
            else if (c == '\r')
            {
                continue;
            }
            else if (c == '\b') // Backspace - supprime le dernier caractère
            {
                if (buffer.Length > 0)
                {
                    buffer = buffer.Substring(0, buffer.Length - 1);
                }
                else
                {
                    // Si le buffer est vide, supprimer du dernier Run
                    FlushBuffer();
                    
                    if (_textBlock.Inlines != null && _textBlock.Inlines.Count > 0)
                    {
                        var lastInline = _textBlock.Inlines[_textBlock.Inlines.Count - 1];
                        if (lastInline is Run lastRun && lastRun.Text != null && lastRun.Text.Length > 0)
                        {
                            if (lastRun.Text.Length == 1)
                            {
                                _textBlock.Inlines.RemoveAt(_textBlock.Inlines.Count - 1);
                            }
                            else
                            {
                                lastRun.Text = lastRun.Text.Substring(0, lastRun.Text.Length - 1);
                            }
                        }
                    }
                }
            }
            else if (c == '\t') // Tabulation
            {
                // Calculer la position actuelle
                int currentPos = buffer.Length;
                int spacesToAdd = 8 - (currentPos % 8);
                if (spacesToAdd == 0) spacesToAdd = 8;
                buffer += new string(' ', spacesToAdd);
            }
            else
            {
                buffer += c;
            }
        }
        FlushBuffer();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _debugLog?.Close();
        _debugLog?.Dispose();
        _pty?.Dispose();
    }
}
