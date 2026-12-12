using Autofac;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TagsCloud.App;

public static class TagCloudApplication
{
    public static Image<Rgba32> Generate(string inputPath, AppSettings settings)
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new AppModule(settings));

        using var container = builder.Build();
        return container.Resolve<TagCloudGenerator>().Generate(inputPath);
    }
}
