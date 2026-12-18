using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public record ImageSettings(Color Background, Size Size, bool AutoSize = false)
{
    public ImageSettings(Color Background) : this(Background, Size.Empty, true)
    {
    }
}