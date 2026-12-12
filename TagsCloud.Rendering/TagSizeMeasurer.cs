using SixLabors.Fonts;
using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public class TagSizeMeasurer(TagSettings tagSettings)
{
    private readonly FontFamily _family = SystemFonts.Get(tagSettings.FontFamily);

    public Rectangle Measure(string word, int fontSize)
    {
        var typeface = _family.CreateFont(fontSize);
        var bounds = TextMeasurer.MeasureBounds(word, new TextOptions(typeface))
            .Inflate(tagSettings.TagGap / 2f, tagSettings.TagGap / 2f);

        return Rectangle.FromLTRB((int)Math.Floor(bounds.Left), (int)Math.Floor(bounds.Top),
            (int)Math.Ceiling(bounds.Right), (int)Math.Ceiling(bounds.Bottom));
    }
}