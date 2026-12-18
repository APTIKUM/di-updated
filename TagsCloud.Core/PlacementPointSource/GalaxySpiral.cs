using SixLabors.ImageSharp;
using TagsCloud.Options;

namespace TagsCloud.Core.PlacementPointSource;

[OptionKey("galaxy", "Галактика")]
public class GalaxySpiral : Spiral
{
    private readonly int _arms;
    private readonly double _depth;
    private readonly double _twist;

    public GalaxySpiral(
        Point center,
        double spiralStep = 5,
        double pointSpacing = 2,
        int arms = 5,
        double depth = 0.35,
        double twist = 0.12)
        : base(center, spiralStep, pointSpacing)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(arms, 2);

        if (!double.IsFinite(depth) || depth < 0 || depth >= 0.5)
            throw new ArgumentOutOfRangeException(nameof(depth));

        if (!double.IsFinite(twist))
            throw new ArgumentOutOfRangeException(nameof(twist));

        _arms = arms;
        _depth = depth;
        _twist = twist;
    }

    protected override (double X, double Y) GetPosition(double angle)
    {
        var radius = SpiralStep * angle;

        var phase = angle - _twist * Math.Sqrt(angle);

        var factor = 1 - _depth
                     + _depth * Math.Cos(_arms * phase);

        return (
            radius * factor * Math.Cos(angle),
            radius * factor * Math.Sin(angle)
        );
    }
}