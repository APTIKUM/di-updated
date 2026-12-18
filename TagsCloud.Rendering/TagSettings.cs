using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Rendering;

public record TagSettings(
    FontFamily FontFamily,
    ColorScheme ColorScheme,
    Color Color,
    int RareWordFontSize,
    int FrequentWordFontSize,
    int TagGap);