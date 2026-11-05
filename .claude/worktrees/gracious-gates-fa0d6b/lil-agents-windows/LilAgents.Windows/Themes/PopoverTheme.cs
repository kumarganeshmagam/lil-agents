using LilAgents.Core;
using System.Windows.Media;

namespace LilAgents.Windows.Themes;

public enum CharacterSize { Large, Medium, Small }

public static class CharacterSizeExtensions
{
    public static double Height(this CharacterSize s) => s switch
    {
        CharacterSize.Large  => 200,
        CharacterSize.Medium => 150,
        CharacterSize.Small  => 100,
        _ => 200
    };
    public static string DisplayName(this CharacterSize s) => s switch
    {
        CharacterSize.Large  => "Large",
        CharacterSize.Medium => "Medium",
        CharacterSize.Small  => "Small",
        _ => "Large"
    };
}

public class PopoverTheme
{
    // Popover
    public required string Name { get; init; }
    public required Color PopoverBg { get; init; }
    public required Color PopoverBorder { get; init; }
    public required double PopoverBorderWidth { get; init; }
    public required double PopoverCornerRadius { get; init; }
    public required Color TitleBarBg { get; init; }
    public required Color TitleText { get; init; }
    public required string TitleFontFamily { get; init; }
    public required double TitleFontSize { get; init; }
    public required TitleFormat TitleFormat { get; init; }
    public required Color SeparatorColor { get; init; }
    // Terminal
    public required string FontFamily { get; init; }
    public required double FontSize { get; init; }
    public required Color TextPrimary { get; init; }
    public required Color TextDim { get; init; }
    public required Color AccentColor { get; init; }
    public required Color ErrorColor { get; init; }
    public required Color SuccessColor { get; init; }
    public required Color InputBg { get; init; }
    public required double InputCornerRadius { get; init; }
    // Bubble
    public required Color BubbleBg { get; init; }
    public required Color BubbleBorder { get; init; }
    public required Color BubbleText { get; init; }
    public required Color BubbleCompletionBorder { get; init; }
    public required Color BubbleCompletionText { get; init; }
    public required double BubbleFontSize { get; init; }
    public required double BubbleCornerRadius { get; init; }

    public string TitleString(AgentProviderKind kind) =>
        AgentProvider.TitleString(kind, TitleFormat);

    // MARK: - Presets

    public static readonly PopoverTheme Midnight = new()
    {
        Name = "Midnight",
        PopoverBg            = C(0.07, 0.07, 0.07, 0.96),
        PopoverBorder        = C(1.0,  0.4,  0.0,  0.7),
        PopoverBorderWidth   = 1.5,
        PopoverCornerRadius  = 12,
        TitleBarBg           = C(0.1,  0.1,  0.1,  1.0),
        TitleText            = C(1.0,  0.4,  0.0,  1.0),
        TitleFontFamily      = "Courier New",
        TitleFontSize        = 10,
        TitleFormat          = TitleFormat.Uppercase,
        SeparatorColor       = C(1.0,  0.4,  0.0,  0.3),
        FontFamily           = "Courier New",
        FontSize             = 11.5,
        TextPrimary          = Colors.White,
        TextDim              = C(0.6,  0.6,  0.6,  1.0),
        AccentColor          = C(1.0,  0.4,  0.0,  1.0),
        ErrorColor           = C(1.0,  0.3,  0.2,  1.0),
        SuccessColor         = C(0.4,  0.65, 0.4,  1.0),
        InputBg              = C(0.12, 0.12, 0.12, 1.0),
        InputCornerRadius    = 4,
        BubbleBg             = C(0.1,  0.1,  0.1,  0.92),
        BubbleBorder         = C(1.0,  0.4,  0.0,  0.6),
        BubbleText           = C(0.7,  0.7,  0.7,  1.0),
        BubbleCompletionBorder = C(0.3, 0.8,  0.3,  0.7),
        BubbleCompletionText   = C(0.3, 0.85, 0.3,  1.0),
        BubbleFontSize       = 10,
        BubbleCornerRadius   = 12,
    };

    public static readonly PopoverTheme Peach = new()
    {
        Name = "Peach",
        PopoverBg            = C(1.0,  0.97, 0.92, 0.97),
        PopoverBorder        = C(0.95, 0.55, 0.65, 0.8),
        PopoverBorderWidth   = 2.5,
        PopoverCornerRadius  = 24,
        TitleBarBg           = C(0.98, 0.93, 0.88, 1.0),
        TitleText            = C(0.85, 0.35, 0.45, 1.0),
        TitleFontFamily      = "Segoe UI",
        TitleFontSize        = 12,
        TitleFormat          = TitleFormat.LowercaseTilde,
        SeparatorColor       = C(0.95, 0.55, 0.65, 0.25),
        FontFamily           = "Segoe UI",
        FontSize             = 12,
        TextPrimary          = C(0.2,  0.18, 0.22, 1.0),
        TextDim              = C(0.5,  0.47, 0.52, 1.0),
        AccentColor          = C(0.85, 0.35, 0.45, 1.0),
        ErrorColor           = C(0.9,  0.3,  0.2,  1.0),
        SuccessColor         = C(0.3,  0.72, 0.5,  1.0),
        InputBg              = C(1.0,  0.98, 0.95, 1.0),
        InputCornerRadius    = 14,
        BubbleBg             = C(1.0,  0.95, 0.90, 0.95),
        BubbleBorder         = C(0.95, 0.55, 0.65, 0.6),
        BubbleText           = C(0.55, 0.5,  0.52, 1.0),
        BubbleCompletionBorder = C(0.3, 0.75, 0.5,  0.7),
        BubbleCompletionText   = C(0.2, 0.6,  0.4,  1.0),
        BubbleFontSize       = 11,
        BubbleCornerRadius   = 14,
    };

    public static readonly PopoverTheme Cloud = new()
    {
        Name = "Cloud",
        PopoverBg            = C(0.94, 0.95, 0.96, 0.98),
        PopoverBorder        = C(0.78, 0.80, 0.84, 0.6),
        PopoverBorderWidth   = 1,
        PopoverCornerRadius  = 16,
        TitleBarBg           = C(0.88, 0.90, 0.93, 1.0),
        TitleText            = C(0.3,  0.3,  0.35, 1.0),
        TitleFontFamily      = "Segoe UI",
        TitleFontSize        = 12,
        TitleFormat          = TitleFormat.LowercaseTilde,
        SeparatorColor       = C(0.8,  0.82, 0.85, 0.4),
        FontFamily           = "Segoe UI",
        FontSize             = 12,
        TextPrimary          = C(0.15, 0.15, 0.2,  1.0),
        TextDim              = C(0.5,  0.5,  0.55, 1.0),
        AccentColor          = C(0.0,  0.47, 0.84, 1.0),
        ErrorColor           = C(0.85, 0.2,  0.15, 1.0),
        SuccessColor         = C(0.2,  0.65, 0.3,  1.0),
        InputBg              = Colors.White,
        InputCornerRadius    = 8,
        BubbleBg             = C(0.94, 0.95, 0.97, 0.95),
        BubbleBorder         = C(0.0,  0.47, 0.84, 0.4),
        BubbleText           = C(0.45, 0.47, 0.52, 1.0),
        BubbleCompletionBorder = C(0.2, 0.7,  0.3,  0.6),
        BubbleCompletionText   = C(0.15,0.55, 0.2,  1.0),
        BubbleFontSize       = 10,
        BubbleCornerRadius   = 12,
    };

    public static readonly PopoverTheme Moss = new()
    {
        Name = "Moss",
        PopoverBg            = C(0.82, 0.84, 0.78, 0.98),
        PopoverBorder        = C(0.55, 0.58, 0.50, 0.8),
        PopoverBorderWidth   = 2,
        PopoverCornerRadius  = 10,
        TitleBarBg           = C(0.72, 0.75, 0.68, 1.0),
        TitleText            = C(0.15, 0.17, 0.12, 1.0),
        TitleFontFamily      = "Consolas",
        TitleFontSize        = 11,
        TitleFormat          = TitleFormat.Capitalized,
        SeparatorColor       = C(0.55, 0.58, 0.50, 0.5),
        FontFamily           = "Consolas",
        FontSize             = 11,
        TextPrimary          = C(0.1,  0.12, 0.08, 1.0),
        TextDim              = C(0.35, 0.38, 0.30, 1.0),
        AccentColor          = C(0.2,  0.22, 0.15, 1.0),
        ErrorColor           = C(0.6,  0.15, 0.1,  1.0),
        SuccessColor         = C(0.15, 0.4,  0.15, 1.0),
        InputBg              = C(0.88, 0.90, 0.84, 1.0),
        InputCornerRadius    = 3,
        BubbleBg             = C(0.82, 0.84, 0.78, 0.95),
        BubbleBorder         = C(0.55, 0.58, 0.50, 0.7),
        BubbleText           = C(0.4,  0.42, 0.38, 1.0),
        BubbleCompletionBorder = C(0.2, 0.5,  0.2,  0.7),
        BubbleCompletionText   = C(0.15,0.4,  0.15, 1.0),
        BubbleFontSize       = 10,
        BubbleCornerRadius   = 8,
    };

    public static IReadOnlyList<PopoverTheme> AllThemes { get; } = [Peach, Midnight, Cloud, Moss];

    public SolidColorBrush ToBrush(Color c) => new(c);
    public Brush PopoverBgBrush => ToBrush(PopoverBg);
    public Brush PopoverBorderBrush => ToBrush(PopoverBorder);
    public Brush TitleBarBgBrush => ToBrush(TitleBarBg);
    public Brush TitleTextBrush => ToBrush(TitleText);
    public Brush SeparatorBrush => ToBrush(SeparatorColor);
    public Brush TextPrimaryBrush => ToBrush(TextPrimary);
    public Brush TextDimBrush => ToBrush(TextDim);
    public Brush AccentBrush => ToBrush(AccentColor);
    public Brush ErrorBrush => ToBrush(ErrorColor);
    public Brush SuccessBrush => ToBrush(SuccessColor);
    public Brush InputBgBrush => ToBrush(InputBg);
    public Brush BubbleBgBrush => ToBrush(BubbleBg);
    public Brush BubbleBorderBrush => ToBrush(BubbleBorder);
    public Brush BubbleTextBrush => ToBrush(BubbleText);

    private static Color C(double r, double g, double b, double a) =>
        Color.FromArgb((byte)(a * 255), (byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
}
