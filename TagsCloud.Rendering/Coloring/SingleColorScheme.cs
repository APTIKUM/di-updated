using SixLabors.ImageSharp;
using TagsCloud.Options;

namespace TagsCloud.Rendering.Coloring;

[OptionKey("single", "один цвет")]
public class SingleColorScheme(Color color) : IColorScheme
{
    public Color GetColor(Tag tag, int index) => color;
}