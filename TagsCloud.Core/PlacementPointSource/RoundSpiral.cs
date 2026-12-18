using SixLabors.ImageSharp;
using TagsCloud.Options;

namespace TagsCloud.Core.PlacementPointSource;

[OptionKey("round", "Круг")]
public class RoundSpiral(Point center, double spiralStep = 5, double pointSpacing = 2)
    : Spiral(center, spiralStep, pointSpacing)
{
    protected override (double X, double Y) GetPosition(double angle)
    {
        var radius = SpiralStep * angle;

        return (
            radius * Math.Cos(angle),
            radius * Math.Sin(angle)
        );
    }

    protected override double GetAngleStep(double angle)
    {
        var radius = SpiralStep * angle;

        return PointSpacing / Math.Sqrt(
            radius * radius + SpiralStep * SpiralStep);
    }
}
