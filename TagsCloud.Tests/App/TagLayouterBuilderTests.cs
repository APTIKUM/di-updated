using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.App;
using TagsCloud.Core.Compact;
using TagsCloud.Core.Layout;
using TagsCloud.Core.PlacementPointSource;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.App;

public class TagLayouterBuilderTests
{
    [Test]
    public void Build_AssignsEachWordItsFrequencyBasedSize()
    {
        var settings = new TagSettings(SystemFonts.Get("Arial"), ColorScheme.Single, Color.Black, 20, 60, 0);
        var layouter = new CloudLayouter(Point.Empty, new RoundSpiral(Point.Empty), new NoRectangleCompactor());
        var builder = new TagLayouterBuilder(layouter, new FontSizeCalculator(settings), new TagSizeMeasurer(settings));

        var tags = builder.Build([
            new("кот", 10),
            new("пёс", 2),
            new("лиса", 6)]);

        tags.Select(tag => (tag.Word, tag.FontSize)).Should().BeEquivalentTo(
            new[] { ("кот", 60), ("пёс", 20), ("лиса", 40) });
    }
}
