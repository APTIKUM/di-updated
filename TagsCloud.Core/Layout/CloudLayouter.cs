using SixLabors.ImageSharp;
using TagsCloud.Core.Compact;
using TagsCloud.Core.PlacementPointSource;

namespace TagsCloud.Core.Layout;

public class CloudLayouter(Point center, IPlacementPointSource placementPointSource, IRectangleCompactor compactor) : ICloudLayouter
{
    private readonly List<Rectangle> _rectangles = [];

    public IReadOnlyList<Rectangle> Rectangles => _rectangles.AsReadOnly();

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rectangleSize.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rectangleSize.Height);

        foreach (var point in placementPointSource.GetPoints())
        {
            var rectangle = CreateCenteredAt(point, rectangleSize);

            if (_rectangles.Exists(rect => rect.IntersectsWith(rectangle)))
                continue;

            rectangle = compactor.MoveTowardsCenter(rectangle, _rectangles, center);
            _rectangles.Add(rectangle);
            return rectangle;
        }

        throw new InvalidOperationException($"No suitable placement point found for rectangle of size {rectangleSize}");
    }

    private static Rectangle CreateCenteredAt(Point center, Size size) =>
        new(center.X - size.Width / 2, center.Y - size.Height / 2, size.Width, size.Height);
}
