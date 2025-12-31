using System.Windows.Media;

namespace P2PChatter.Models
{
    public enum ThemeType
    {
        Matrix,
        Cyberpunk,
        Terminal,
        Redline,
        Synthwave
    }

    public class Theme
    {
        public ThemeType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PrimaryColor { get; set; } = string.Empty;
        public string SecondaryColor { get; set; } = string.Empty;
        public string BackgroundColor { get; set; } = string.Empty;
        public string TextColor { get; set; } = string.Empty;
        public string SurfaceColor { get; set; } = string.Empty;
        public bool HasScanlines { get; set; } = true;
        public bool HasGlow { get; set; } = true;

        public static Theme Matrix => new Theme
        {
            Type = ThemeType.Matrix,
            Name = "Matrix Green",
            PrimaryColor = "#00ff00",
            SecondaryColor = "#00cc00",
            BackgroundColor = "#000000",
            TextColor = "#00ff00",
            SurfaceColor = "#001a00"
        };

        public static Theme Cyberpunk => new Theme
        {
            Type = ThemeType.Cyberpunk,
            Name = "Neon Cyberpunk",
            PrimaryColor = "#ff006e",
            SecondaryColor = "#00d9ff",
            BackgroundColor = "#0a0a1a",
            TextColor = "#ffffff",
            SurfaceColor = "#1a1a2e"
        };

        public static Theme Terminal => new Theme
        {
            Type = ThemeType.Terminal,
            Name = "Terminal Blue",
            PrimaryColor = "#00aaff",
            SecondaryColor = "#ffff00",
            BackgroundColor = "#001122",
            TextColor = "#00aaff",
            SurfaceColor = "#002244"
        };

        public static Theme Redline => new Theme
        {
            Type = ThemeType.Redline,
            Name = "Dark Red Hacker",
            PrimaryColor = "#ff3333",
            SecondaryColor = "#ffaa00",
            BackgroundColor = "#1a0000",
            TextColor = "#ff3333",
            SurfaceColor = "#330000"
        };

        public static Theme Synthwave => new Theme
        {
            Type = ThemeType.Synthwave,
            Name = "Violet Synthwave",
            PrimaryColor = "#ff00ff",
            SecondaryColor = "#00ffff",
            BackgroundColor = "#1a0028",
            TextColor = "#ff00ff",
            SurfaceColor = "#2a0040"
        };
    }
}
