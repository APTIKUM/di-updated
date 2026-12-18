using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.Options;

namespace TagsCloud.Rendering.Coloring;

[OptionKey("random", "случайный")]
public class RandomColorScheme(Random random) : IColorScheme
{
    public Color GetColor(Tag tag, int index)
    {
        var pixel = new Rgb24(
            (byte)random.Next(256),
            (byte)random.Next(256),
            (byte)random.Next(256));

        return Color.FromPixel(pixel);
    }
}
