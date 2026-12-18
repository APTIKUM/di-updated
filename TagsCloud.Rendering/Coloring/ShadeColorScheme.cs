using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.Options;

namespace TagsCloud.Rendering.Coloring;

[OptionKey("shade", "оттенки")]
public class ShadeColorScheme(Color baseColor) : IColorScheme
{
    private static readonly float[] Shades = [0f, 0.2f, -0.2f, 0.35f, -0.35f];
    private readonly Rgba32 _basePixel = baseColor.ToPixel<Rgba32>();

    public Color GetColor(Tag tag, int index)
    {
        var shade = Shades[Math.Abs(index % Shades.Length)];
        var target = shade >= 0 ? byte.MaxValue : byte.MinValue;

        return Color.FromPixel(new Rgba32(
            Blend(_basePixel.R), Blend(_basePixel.G), Blend(_basePixel.B), _basePixel.A));

        byte Blend(byte channel) =>
            (byte)MathF.Round(channel + (target - channel) * MathF.Abs(shade));
    }
}
