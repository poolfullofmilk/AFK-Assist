using MudBlazor;

namespace AFKAssist.Desktop.Theming;

public static class AppTheme
{
    private const string HeadingWeight = "700";
    private const string NormalLetterSpacing = "normal";

    private const string ChromeSurface = "#141414";
    private const string PageBackground = "#202020";
    private const string RaisedSurface = "#2a2a2a";

    private const string AccentBlue = "#3d8bfd";
    private const string AccentBlueDarken = "#2b74e0";

    private const string TextStrong = "rgba(255,255,255, 0.85)";
    private const string TextMedium = "rgba(255,255,255, 0.60)";
    private const string TextFaint = "rgba(255,255,255, 0.35)";
    private const string LineStrong = "rgba(255,255,255, 0.15)";

    private const string SlightShadow = "0 2px 8px rgba(0,0,0, 0.25)";
    private const string PanelShadow = "0 8px 24px -10px rgba(0,0,0, 0.6)";

    public static readonly MudTheme Custom = new()
    {
        PaletteDark = new PaletteDark
        {
            Primary = Colors.Gray.Lighten1,

            Info = AccentBlue,
            InfoDarken = AccentBlueDarken,
            Warning = "#f5b544",

            AppbarBackground = ChromeSurface,
            AppbarText = TextStrong,

            Background = PageBackground,
            Surface = RaisedSurface,

            TextPrimary = TextStrong,
            TextSecondary = TextMedium,
            TextDisabled = TextFaint,

            ActionDefault = TextMedium,
            ActionDisabled = TextFaint,

            HoverOpacity = 0.12,

            Divider = LineStrong,
            LinesInputs = LineStrong,

            OverlayDark = "rgba(0, 0, 0, 0.5)",
            Black = "#000000",
        },
        Shadows = new Shadow
        {
            Elevation = ["none", SlightShadow, .. Enumerable.Repeat(PanelShadow, 24)],
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["Nunito", "Segoe UI", "Roboto", "Helvetica", "Arial"],
                LetterSpacing = NormalLetterSpacing,
                FontSize = "1rem",
                LineHeight = "1.5",
            },
            H5 = new H5Typography
            {
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            H6 = new H6Typography
            {
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            Subtitle1 = new Subtitle1Typography { LetterSpacing = NormalLetterSpacing },
            Subtitle2 = new Subtitle2Typography { LetterSpacing = NormalLetterSpacing },
            Body1 = new Body1Typography { LetterSpacing = NormalLetterSpacing },
            Body2 = new Body2Typography { LetterSpacing = NormalLetterSpacing },
            Button = new ButtonTypography
            {
                LetterSpacing = NormalLetterSpacing,
                TextTransform = "none",
            },
            Caption = new CaptionTypography { LetterSpacing = NormalLetterSpacing },
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "15px",
            AppbarHeight = "55px",
        },
    };
}
