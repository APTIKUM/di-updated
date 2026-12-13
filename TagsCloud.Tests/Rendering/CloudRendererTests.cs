using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.Rendering;

public class CloudRendererTests
{
    private const int Padding = 10;
    private const int FontSize = 20;
    private static readonly TagSettings Settings = new(
        SystemFonts.Get("Arial"),
        ColorScheme.Single,
        Color.White,
        FontSize,
        FontSize,
        0);

    [Test]
    public void Render_SizesImageToCloudBoundsPlusPadding()
    {
        var first = new Tag("кот", new Rectangle(-80, -30, 70, 40), FontSize, Point.Empty);
        var second = new Tag("пёс", new Rectangle(20, 20, 70, 40), FontSize, Point.Empty);

        using var image = CreateRenderer().Render([first, second]);

        var cloud = Rectangle.Union(first.Bounds, second.Bounds);

        image.Size.Should().Be(new Size(cloud.Width + 2 * Padding, cloud.Height + 2 * Padding));
    }

    private static CloudRenderer CreateRenderer() =>
        new(new ImageSettings(Padding, Color.White), Settings, new SingleColorScheme(Color.Black));
}
