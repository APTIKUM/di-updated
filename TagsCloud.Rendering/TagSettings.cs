using SixLabors.ImageSharp;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Rendering;

public record TagSettings(
    string FontFamily,
    ColorScheme ColorScheme,
    Color Color,
    int MinSize,
    int MaxSize,
    int TagGap);