using MudBlazor;

namespace AFKAssist.Desktop.Theming;

public static class AppTheme
{
    public static readonly string[] FontFamily =
    [
        "Nunito",
        "Segoe UI",
        "Roboto",
        "Helvetica",
        "Arial",
    ];

    private const string LabelWeight = "500";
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
    private const string LineFaint = "rgba(255,255,255, 0.10)";

    private const string SlightShadow = "0 2px 8px rgba(0,0,0, 0.25)";
    private const string PanelShadow = "0 8px 24px -10px rgba(0,0,0, 0.6)";

    public static readonly MudTheme Custom = new()
    {
        PaletteDark = new PaletteDark
        {
            Primary = Colors.Gray.Lighten1,
            Secondary = AccentBlue,
            Tertiary = TextMedium,

            Info = AccentBlue,
            InfoDarken = AccentBlueDarken,
            Warning = "#f5b544",

            AppbarBackground = ChromeSurface,
            AppbarText = TextStrong,
            DrawerBackground = ChromeSurface,
            DrawerText = TextStrong,
            DrawerIcon = TextStrong,

            Background = PageBackground,
            Surface = RaisedSurface,
            BackgroundGray = PageBackground,

            TextPrimary = TextStrong,
            TextSecondary = TextMedium,
            TextDisabled = TextFaint,

            ActionDefault = TextMedium,
            ActionDisabled = TextFaint,

            HoverOpacity = 0.12,

            PrimaryDarken = Colors.Gray.Darken2,
            PrimaryLighten = Colors.Gray.Lighten4,
            SecondaryDarken = AccentBlueDarken,
            SecondaryLighten = Colors.Shades.White,
            TertiaryDarken = Colors.Gray.Darken3,
            TertiaryLighten = Colors.Gray.Lighten2,

            Divider = LineStrong,
            DividerLight = LineFaint,
            LinesDefault = LineStrong,
            LinesInputs = LineStrong,

            Dark = RaisedSurface,
            DarkLighten = Colors.Gray.Darken3,
            DarkDarken = PageBackground,

            TableLines = LineStrong,
            TableStriped = "rgba(255,255,255, 0.05)",
            TableHover = "rgba(0,0,0, 0.12)",

            OverlayDark = "rgba(0, 0, 0, 0.5)",
            OverlayLight = "rgba(255, 255, 255, 0.15)",
            Black = "#000000",
            White = "#ffffff",
            GrayDefault = Colors.Gray.Default,
            GrayLight = Colors.Gray.Lighten2,
            GrayLighter = Colors.Gray.Lighten4,
            GrayDark = Colors.Gray.Darken2,
            GrayDarker = Colors.Gray.Darken4,
            Skeleton = LineFaint,
        },
        Shadows = new Shadow
        {
            Elevation = ["none", SlightShadow, .. Enumerable.Repeat(PanelShadow, 24)],
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = FontFamily,
                LetterSpacing = NormalLetterSpacing,
                FontSize = "1rem",
                LineHeight = "1.5",
            },
            H1 = new H1Typography
            {
                FontFamily = FontFamily,
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            H2 = new H2Typography
            {
                FontFamily = FontFamily,
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            H3 = new H3Typography
            {
                FontFamily = FontFamily,
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            H4 = new H4Typography
            {
                FontFamily = FontFamily,
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            H5 = new H5Typography
            {
                FontFamily = FontFamily,
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            H6 = new H6Typography
            {
                FontFamily = FontFamily,
                FontWeight = HeadingWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            Subtitle1 = new Subtitle1Typography
            {
                FontFamily = FontFamily,
                LetterSpacing = NormalLetterSpacing,
            },
            Subtitle2 = new Subtitle2Typography
            {
                FontFamily = FontFamily,
                FontWeight = LabelWeight,
                LetterSpacing = NormalLetterSpacing,
            },
            Body1 = new Body1Typography
            {
                FontFamily = FontFamily,
                LetterSpacing = NormalLetterSpacing,
            },
            Body2 = new Body2Typography
            {
                FontFamily = FontFamily,
                LetterSpacing = NormalLetterSpacing,
            },
            Button = new ButtonTypography
            {
                FontFamily = FontFamily,
                FontWeight = LabelWeight,
                LetterSpacing = NormalLetterSpacing,
                TextTransform = "none",
            },
            Caption = new CaptionTypography
            {
                FontFamily = FontFamily,
                LetterSpacing = NormalLetterSpacing,
            },
            Overline = new OverlineTypography
            {
                FontFamily = FontFamily,
                LetterSpacing = NormalLetterSpacing,
                TextTransform = "none",
            },
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "15px",
            AppbarHeight = "55px",
        },
    };
}
