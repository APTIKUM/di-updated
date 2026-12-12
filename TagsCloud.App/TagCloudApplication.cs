using Autofac;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.Core;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.App;

public static class TagCloudApplication
{
    public static string DefaultShape => CoreModule.DefaultShape;
    public static IEnumerable<string> ShapeNames => CoreModule.ShapeNames;

    public static Image<Rgba32> Generate(string inputPath, AppSettings settings)
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new AppModule(settings));

        using var container = builder.Build();
        return container.Resolve<TagCloudGenerator>().Generate(inputPath);
    }
}
