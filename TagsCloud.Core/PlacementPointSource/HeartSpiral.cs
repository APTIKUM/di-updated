using SixLabors.ImageSharp;
using TagsCloud.Options;

namespace TagsCloud.Core.PlacementPointSource;

[OptionKey("heart", "Сердце")]
public class HeartSpiral(Point center, double spiralStep = 5, double pointSpacing = 2)
    : Spiral(center, spiralStep, pointSpacing)
{
    protected override (double X, double Y) GetPosition(double angle)
    {
        var radius = SpiralStep * angle;

        var sin = Math.Sin(angle);
        var cos = Math.Cos(angle);

        var x = 16 * sin * sin * sin;
        var y =
            13 * cos
            - 5 * Math.Cos(2 * angle)
            - 2 * Math.Cos(3 * angle)
            - Math.Cos(4 * angle);


        x /= 17.0;
        y /= 17.0;

        return (radius * x, -radius * y);
    }
}
