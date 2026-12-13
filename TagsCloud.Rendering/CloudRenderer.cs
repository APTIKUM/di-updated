using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Rendering;

public class CloudRenderer(
    ImageSettings imageSettings,
    TagSettings tagSettings,
    IColorScheme colorScheme)
{
    public Image<Rgba32> Render(IReadOnlyList<Tag> tags)
    {
        if (tags is null || tags.Count == 0)
            throw new ArgumentException("Tags list cannot be null or empty", nameof(tags));

        var minX = tags.Min(r => r.Bounds.Left);
        var minY = tags.Min(r => r.Bounds.Top);

        var width = tags.Max(r => r.Bounds.Right) - minX + imageSettings.Padding * 2;
        var height = tags.Max(r => r.Bounds.Bottom) - minY + imageSettings.Padding * 2;

        var image = new Image<Rgba32>(width, height, imageSettings.Background.ToPixel<Rgba32>());

        image.Mutate(ctx => ctx.Paint(canvas =>
        {
            for (var i = 0; i < tags.Count; i++)
            {
                var tag = tags[i];
                var options = new RichTextOptions(tagSettings.FontFamily.CreateFont(tag.FontSize))
                {
                    Origin = new PointF(
                        tag.Bounds.Left - minX + imageSettings.Padding - tag.GlyphOffset.X,
                        tag.Bounds.Top - minY + imageSettings.Padding - tag.GlyphOffset.Y)
                };

                var color = colorScheme.GetColor(tag, i);

                canvas.DrawText(options, tag.Word, Brushes.Solid(color), pen: null);
            }
        }));

        return image;
    }
}
