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
        0,
        Color.White);

    [Test]
    public void Render_DrawsTagsInsideTheirBounds()
    {
        var imageSettings = DefaultImageSettings with { Padding = 10 };

        using var container = BuildContainer(DefaultTagSettings, imageSettings);

        var offsetBetweenTags = new Size(150, 150);
        var first = CreateTag(container, "кот", 20, new Point(-100, -50));
        var second = CreateTag(container, "пёс", 20, first.Bounds.Location + offsetBetweenTags);

        using var image = container.Resolve<CloudRenderer>().Render([first, second]);

        var tagPixels = GetNonBackgroundPixels(image, imageSettings.Background).ToList();

        var firstOnImage = new Point(imageSettings.Padding, imageSettings.Padding);
        var firstBounds = new Rectangle(firstOnImage, first.Bounds.Size);
        var secondBounds = new Rectangle(firstOnImage + offsetBetweenTags, second.Bounds.Size);

        tagPixels.Should().Contain(p => firstBounds.Contains(p));
        tagPixels.Should().Contain(p => secondBounds.Contains(p));
        tagPixels.Should().OnlyContain(p => firstBounds.Contains(p) || secondBounds.Contains(p));
    }

    [Test]
    public void Render_DrawsTagsWithCorrectlySpacedGap()
    {
        var tagSettings = DefaultTagSettings with { TagGap = 20 };

        using var container = BuildContainer(tagSettings, DefaultImageSettings);

        var first = CreateTag(container, "кот", 20, new Point(-100, -50));
        var second = CreateTag(container, "пёс", 20, new Point(first.Bounds.Right, first.Bounds.Top));

        using var image = container.Resolve<CloudRenderer>().Render([first, second]);

        var tagPixels = GetNonBackgroundPixels(image, DefaultImageSettings.Background).ToList();

        var boundaryX = DefaultImageSettings.Padding + first.Bounds.Width;
        var gapStart = boundaryX - tagSettings.TagGap / 2;
        var gapEnd = gapStart + tagSettings.TagGap;

        tagPixels.Should().Contain(p => p.X < gapStart);
        tagPixels.Should().Contain(p => p.X >= gapEnd);
        tagPixels.Should().NotContain(p => p.X >= gapStart && p.X < gapEnd);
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
