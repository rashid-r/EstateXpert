using System.Drawing;

namespace EstateXpert.Presentation.Utilities
{
    public static class UIConstants
    {
        // Colors
        public static readonly Color BrandColor = Color.FromArgb(67, 97, 238);
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);
        public static readonly Color TextLight = Color.FromArgb(100, 116, 139);
        public static readonly Color BackgroundLight = Color.White;
        public static readonly Color ErrorColor = Color.Red;
        
        // Button States
        public static readonly Color ButtonHoverColor = Color.FromArgb(50, 80, 220); // Darker blue
        public static readonly Color ButtonDisabledColor = Color.Gray;

        // Fonts
        public static Font GetTitleFont(float size) => new Font("Segoe UI", size, FontStyle.Bold);
        public static Font GetRegularFont(float size) => new Font("Segoe UI", size, FontStyle.Regular);
        public static Font GetBoldFont(float size) => new Font("Segoe UI", size, FontStyle.Bold);
    }
}
