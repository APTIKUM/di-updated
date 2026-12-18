using Autofac;
using SixLabors.ImageSharp;
using TagsCloud.Rendering.Coloring;
using TagsCloud.Options;

namespace TagsCloud.Rendering;

public class RenderingModule(TagSettings tagSettings, ImageSettings imageSettings) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterInstance(tagSettings);
        builder.RegisterInstance(imageSettings);

        builder.RegisterType<FontSizeCalculator>();
        builder.RegisterType<TagSizeMeasurer>();
        builder.RegisterType<CloudRenderer>();

        var schemeType = OptionCatalog<IColorScheme>.GetImplementation(tagSettings.ColorScheme);

        builder.RegisterType(schemeType)
            .As<IColorScheme>()
            .WithParameter(new TypedParameter(typeof(Color), tagSettings.Color));

        builder.RegisterInstance(Random.Shared);
    }
}
