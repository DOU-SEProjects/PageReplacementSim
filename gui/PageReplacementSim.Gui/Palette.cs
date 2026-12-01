using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui;

/// <summary>Uygulamanın tüm renkleri tek yerde. XAML'de {x:Static local:Palette.X} ile kullanılır.</summary>
public static class Palette
{
    private static SolidColorBrush B(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }

    public static readonly SolidColorBrush Bg = B("#F3F5F9");
    public static readonly SolidColorBrush Card = B("#FFFFFF");
    public static readonly SolidColorBrush Line = B("#E2E8F0");
    public static readonly SolidColorBrush Subtle = B("#F1F5F9");
    public static readonly SolidColorBrush Ghost = B("#F8FAFC");
    public static readonly SolidColorBrush Text = B("#0F172A");
    public static readonly SolidColorBrush Muted = B("#64748B");
    public static readonly SolidColorBrush Faint = B("#94A3B8");
    public static readonly SolidColorBrush Header = B("#0F172A");
    public static readonly SolidColorBrush CurrentColumn = B("#E0E7FF");

    public static readonly SolidColorBrush Hit = B("#15803D");
    public static readonly SolidColorBrush HitBg = B("#DCFCE7");
    public static readonly SolidColorBrush Fault = B("#DC2626");
    public static readonly SolidColorBrush FaultBg = B("#FEE2E2");
    public static readonly SolidColorBrush Warn = B("#B45309");
    public static readonly SolidColorBrush WarnBg = B("#FEF3C7");

    public static readonly SolidColorBrush Fifo = B("#2563EB");
    public static readonly SolidColorBrush FifoLight = B("#DBEAFE");
    public static readonly SolidColorBrush Lru = B("#9333EA");
    public static readonly SolidColorBrush LruLight = B("#F3E8FF");
    public static readonly SolidColorBrush Opt = B("#0D9488");
    public static readonly SolidColorBrush OptLight = B("#CCFBF1");
    public static readonly SolidColorBrush Clock = B("#EA580C");
    public static readonly SolidColorBrush ClockLight = B("#FFEDD5");

    public static SolidColorBrush Algo(AlgorithmKind kind) => kind switch
    {
        AlgorithmKind.Fifo => Fifo,
        AlgorithmKind.Lru => Lru,
        AlgorithmKind.Optimal => Opt,
        _ => Clock,
    };

    public static SolidColorBrush AlgoLight(AlgorithmKind kind) => kind switch
    {
        AlgorithmKind.Fifo => FifoLight,
        AlgorithmKind.Lru => LruLight,
        AlgorithmKind.Optimal => OptLight,
        _ => ClockLight,
    };

    public static readonly FontFamily Mono = new("Cascadia Mono, Consolas");
}

/// <summary>Kodla oluşturulan görsellerde tekrar eden küçük yardımcılar.</summary>
internal static class Ui
{
    public static TextBlock Text(string text, double size = 14, Brush? color = null, FontWeight? weight = null,
        bool mono = false, TextAlignment align = TextAlignment.Left)
    {
        var tb = new TextBlock
        {
            Text = text,
            FontSize = size,
            Foreground = color ?? Palette.Text,
            FontWeight = weight ?? FontWeights.Normal,
            TextAlignment = align,
            VerticalAlignment = VerticalAlignment.Center,
        };
        if (mono) tb.FontFamily = Palette.Mono;
        if (align == TextAlignment.Center) tb.HorizontalAlignment = HorizontalAlignment.Center;
        return tb;
    }

    public static Border Chip(UIElement child, Brush background, Brush? border = null, double radius = 8,
        Thickness? padding = null, Thickness? margin = null) => new()
    {
        Child = child,
        Background = background,
        BorderBrush = border ?? background,
        BorderThickness = new Thickness(border is null ? 0 : 1.5),
        CornerRadius = new CornerRadius(radius),
        Padding = padding ?? new Thickness(10, 6, 10, 6),
        Margin = margin ?? new Thickness(0),
    };

    public static TextBlock Arrow(string glyph = "→") =>
        new() { Text = glyph, FontSize = 18, Foreground = Palette.Faint, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 6, 0) };
}
