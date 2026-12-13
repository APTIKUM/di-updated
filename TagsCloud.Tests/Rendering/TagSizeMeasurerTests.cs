using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.Rendering;

[TestFixture]
public class TagSizeMeasurerTests
{
    [TestCase(4, 2)]
    [TestCase(5, 3)]
    [TestCase(0, 0)]
    [TestCase(-6, -3)]
    public void Measure_ExpandsEachEdgeByHalfTheGapRoundedUp(int gap, int inset)
    {
        var settings = new TagSettings(
            SystemFonts.Get("Arial"), ColorScheme.Single, Color.White,
            20, 20, 0);

        var baseline = new TagSizeMeasurer(settings)
            .Measure("Тег", 20);

        var actual = new TagSizeMeasurer(settings with { TagGap = gap })
            .Measure("Тег", 20);

        actual.Should().Be(Rectangle.FromLTRB(
            baseline.Left - inset,
            baseline.Top - inset,
            baseline.Right + inset,
            baseline.Bottom + inset));
    }
}
