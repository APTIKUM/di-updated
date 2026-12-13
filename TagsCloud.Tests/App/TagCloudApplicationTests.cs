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
    private DirectoryInfo _directory = null!;

    [SetUp]
    public void SetUp() => _directory = Directory.CreateTempSubdirectory();

    [TearDown]
    public void TearDown() => _directory.Delete(recursive: true);

    [Test]
    public void Generate_RepeatingInputAfterAnotherCloud_ReproducesFirstImage()
    {
        var input = Path.Combine(_directory.FullName, "words.txt");
        File.WriteAllText(input, "кот кот собака лиса мышь");

        var otherInput = Path.Combine(_directory.FullName, "other.txt");
        File.WriteAllText(otherInput, "дом");

        var settings = new AppSettings(false,
            CloudShape.Round,
            new TagSettings(SystemFonts.Get("Arial"), ColorScheme.Single, Color.Black, 20, 40, 0),
            new ImageSettings(10, Color.White),
            new HashSet<PartOfSpeech> { PartOfSpeech.Noun });

        using var first = TagCloudApplication.Generate(input, settings);
        using var other = TagCloudApplication.Generate(otherInput, settings);
        using var repeated = TagCloudApplication.Generate(input, settings);

        var expected = new Rgba32[first.Width * first.Height];
        var actual = new Rgba32[repeated.Width * repeated.Height];
        first.CopyPixelDataTo(expected);
        repeated.CopyPixelDataTo(actual);

        repeated.Size.Should().Be(first.Size);
        actual.Should().Equal(expected);
    }
}
