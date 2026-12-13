using FluentAssertions;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.Rendering;

public class FontSizeCalculatorTests
{
    [TestCase(2, 2, 10, 20)]
    [TestCase(6, 2, 10, 40)]
    [TestCase(10, 2, 10, 60)]
    [TestCase(3, 3, 3, 20)]
    public void Calculate_ScalesFrequencyIntoFontSizeRange(int count, int min, int max, int expected)
    {
        var calculator = new FontSizeCalculator(new TagSettings(
            SystemFonts.Get("Arial"), ColorScheme.Single, Color.White,
                20,60, 0));

        calculator.Calculate(count, min, max).Should().Be(expected);
    }
}
