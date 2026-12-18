using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.App;
using TagsCloud.Core.PlacementPointSource;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Tests.App;

public class TagCloudApplicationTests
{
    [Test]
    public void Generate_RepeatingInputAfterAnotherCloud_ReproducesFirstImage()
    {
        using var stream1 = new MemoryStream("кот кот собака лиса мышь"u8.ToArray());
        using var stream2 = new MemoryStream("дом"u8.ToArray());

        var settings = new AppSettings(false,
            CloudShape.Round,
            new TagSettings(SystemFonts.Get("Arial"), ColorScheme.Single, Color.Black, 20, 40, 0),
            new ImageSettings( Color.White, new Size(600, 600)),
            new HashSet<PartOfSpeech> { PartOfSpeech.Noun });

        using var first = TagCloudApplication.Generate(stream1, ".txt", settings);
        using var other = TagCloudApplication.Generate(stream2, ".txt", settings);

        stream1.Position = 0;
        using var repeated = TagCloudApplication.Generate(stream1, ".txt", settings);

        var expected = new Rgba32[first.Width * first.Height];
        var actual = new Rgba32[repeated.Width * repeated.Height];
        first.CopyPixelDataTo(expected);
        repeated.CopyPixelDataTo(actual);

        repeated.Size.Should().Be(first.Size);
        actual.Should().Equal(expected);
    }
}
