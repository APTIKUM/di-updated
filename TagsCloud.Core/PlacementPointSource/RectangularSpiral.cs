using SixLabors.ImageSharp;
using TagsCloud.Options;

namespace TagsCloud.Core.PlacementPointSource;

[OptionKey("rectangular", "Прямоугольник")]
public class RectangularSpiral : Spiral
{
    private readonly double _scaleX;
    private readonly double _scaleY;

    public RectangularSpiral(
        Point center,
        double spiralStep = 5,
        double pointSpacing = 2,
        double aspectRatio = 0.5)
        : base(center, spiralStep, pointSpacing)
    {
        if (!double.IsFinite(aspectRatio) || aspectRatio <= 0)
            throw new ArgumentOutOfRangeException(nameof(aspectRatio));

        _scaleX = Math.Min(1, aspectRatio);
        _scaleY = Math.Min(1, 1 / aspectRatio);
    }

    protected override (double X, double Y) GetPosition(double angle)
    {
        var radius = SpiralStep * angle;
        var cos = Math.Cos(angle);
        var sin = Math.Sin(angle);

        var factor = Math.Max(Math.Abs(cos), Math.Abs(sin));

        return (
            _scaleX * radius * cos / factor,
            _scaleY * radius * sin / factor
        );
    }
}