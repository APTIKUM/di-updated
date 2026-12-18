using SixLabors.ImageSharp;

namespace TagsCloud.Core.Layout;

public interface ICloudLayouter
{
    Rectangle PutNextRectangle(Size rectangleSize);
}