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
    private const int DefaultFontSize = 12;
    private const string DefaultFontFamily = "Fira Code";
    private string terminal;
    private int _cols = 80;
    private int _rows = 24;
    
    public MainWindow()
    {
        InitializeComponent();
        var stackPanel = new StackPanel();
        Content = stackPanel;
        _textBlock = new TextBlock
        {
            FontFamily = DefaultFontFamily,
            FontSize = DefaultFontSize,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch,
            TextWrapping = TextWrapping.Wrap,
        };

        stackPanel.Children.Add(_textBlock);

        this.SizeChanged += OnWindowSizeChanged;
        this.Width = 800;
        this.Height = 600;

        //read file testAsciicode.txt
        string loadFiles = File.ReadAllText("testAsciiCode.txt");

        this.terminal = loadFiles;
        UpdateTextBlockContent(this.terminal, this.Width, this.Height);
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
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
        }
        
        UpdateTextBlockContent(this.terminal, e.NewSize.Width, e.NewSize.Height);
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
            return (c >= '@' && c <= '~');
        else if (codeType == "OSC")
            return c == '\x07' || c == '\x9c';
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
        _textBlock.Inlines.Clear();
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
                _textBlock.Inlines.Add(run);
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
                else
                {
                    escapeCode += c;
                    if (isEndOfEscapeCode(c, ANSIscapeType))
                    {
                        if (ANSIscapeType == "CSI")
                        {
                            string parameters = escapeCode.Substring(0, escapeCode.Length - 1);
                            string[] paramList = parameters.Split(';');
                            string command = escapeCode[escapeCode.Length - 1].ToString();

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
                                    
                                    int code = int.Parse(paramList[i]);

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
    }
}