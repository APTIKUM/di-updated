using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.Rendering;

public class CloudRendererTests
{
    private const int FontSize = 20;
    private static readonly TagSettings Settings = new(
        SystemFonts.Get("Arial"),
        ColorScheme.Single,
        Color.White,
        FontSize,
        FontSize,
        0);

    [TestCase(600, 600)]
    [TestCase(800, 600)]
    [TestCase(600, 800)]
    [TestCase(10, 10)]
    public void Render_SizesImageEqualImageSettingsSize(int width, int height)
    {
        var first = new Tag("кот", new Rectangle(-80, -30, 70, 40), FontSize, Point.Empty);
        var second = new Tag("пёс", new Rectangle(20, 20, 70, 40), FontSize, Point.Empty);

        var imageSettings = new ImageSettings(Color.White, new Size(width, height));

        using var image = new CloudRenderer(
                imageSettings,
                Settings,
                new SingleColorScheme(Color.Black))
            .Render([first, second]);

        image.Size.Should().Be(imageSettings.Size);
    }
}
