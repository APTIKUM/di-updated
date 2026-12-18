using Autofac;
using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.Rendering;

[TestFixture, Category("Integration")]
public class RenderingModuleIntegrationTests
{
    private static readonly TagSettings DefaultTagSettings = new(
        SystemFonts.Get("Arial"),
        ColorScheme.Single,
        Color.Black,
        20,
        40,
        0);

    private static readonly ImageSettings DefaultImageSettings = new (
        Color.White,
        new Size(2000, 2000));

    [Test]
    public void Render_DrawsTagsInsideTheirBounds()
    {
        var imageSettings = DefaultImageSettings;

        using var container = BuildContainer(DefaultTagSettings, imageSettings);

        var offsetBetweenTags = new Size(150, 150);
        var first = CreateTag(container, "кот", 20, new Point(-100, -50));
        var second = CreateTag(container, "пёс", 20,
            first.Bounds.Location + offsetBetweenTags);

        using var image = container.Resolve<CloudRenderer>()
            .Render([first, second]);

        var tagPixels = GetNonBackgroundPixels(image, imageSettings.Background)
            .ToList();

        var cloudBounds = Rectangle.Union(first.Bounds, second.Bounds);

        var firstOnImage = new Point(
            (image.Width - cloudBounds.Width) / 2,
            (image.Height - cloudBounds.Height) / 2);

        var firstBounds = new Rectangle(firstOnImage, first.Bounds.Size);
        var secondBounds = new Rectangle(
            firstOnImage + offsetBetweenTags, second.Bounds.Size);

        tagPixels.Should().Contain(p => firstBounds.Contains(p));
        tagPixels.Should().Contain(p => secondBounds.Contains(p));

        // Учитываем погрешность растеризации текста.
        firstBounds.Inflate(1, 1);
        secondBounds.Inflate(1, 1);

        tagPixels.Should().OnlyContain(p =>
            firstBounds.Contains(p) || secondBounds.Contains(p));
    }

    [Test]
    public void Render_DrawsTagsWithCorrectlySpacedGap()
    {
        var tagSettings = DefaultTagSettings with { TagGap = 20 };

        using var container = BuildContainer(tagSettings, DefaultImageSettings);

        var first = CreateTag(container, "кот", 20, new Point(-100, -50));
        var second = CreateTag(container, "пёс", 20,
            new Point(first.Bounds.Right, first.Bounds.Top));

        using var image = container.Resolve<CloudRenderer>()
            .Render([first, second]);

        var tagPixels = GetNonBackgroundPixels(image, DefaultImageSettings.Background)
            .ToList();

        var cloudBounds = Rectangle.Union(first.Bounds, second.Bounds);
        var offsetX = (image.Width - cloudBounds.Width) / 2f;

        var boundaryX = offsetX + first.Bounds.Width;
        var gapStart = boundaryX - tagSettings.TagGap / 2f;
        var gapEnd = boundaryX + tagSettings.TagGap / 2f;

        const int tolerance = 1;

        tagPixels.Should().Contain(p => p.X < gapStart);
        tagPixels.Should().Contain(p => p.X >= gapEnd);

        tagPixels.Should().NotContain(p =>
            p.X >= gapStart + tolerance &&
            p.X < gapEnd - tolerance);
    }

    private static IEnumerable<Point> GetNonBackgroundPixels(Image<Rgba32> image, Color background)
    {
        var backgroundPixel = background.ToPixel<Rgba32>();

        return
            from y in Enumerable.Range(0, image.Height)
            from x in Enumerable.Range(0, image.Width)
            where image[x, y] != backgroundPixel
            select new Point(x, y);
    }

    private static Tag CreateTag(IContainer container, string word, int fontSize, Point location)
    {
        var bounds = container.Resolve<TagSizeMeasurer>().Measure(word, fontSize);

        return new Tag(
            word,
            new Rectangle(location, bounds.Size),
            fontSize,
            bounds.Location);
    }

    private static IContainer BuildContainer(TagSettings tagSettings, ImageSettings imageSettings)
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new RenderingModule(tagSettings, imageSettings));

        return builder.Build();
    }
}
