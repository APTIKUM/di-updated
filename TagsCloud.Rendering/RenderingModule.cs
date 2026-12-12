using Autofac;
using SixLabors.ImageSharp;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Rendering;

public class RenderingModule(TagSettings tagSettings, ImageSettings imageSettings) : Module
{
    private static readonly Dictionary<ColorScheme, Type> Schemes = new()
    {
        [ColorScheme.Single] = typeof(SingleColorScheme),
        [ColorScheme.Random] = typeof(RandomColorScheme),
        [ColorScheme.Shade] = typeof(ShadeColorScheme),
    };

    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterInstance(tagSettings);
        builder.RegisterInstance(imageSettings);

        builder.RegisterType<FontSizeCalculator>();
        builder.RegisterType<TagSizeMeasurer>();
        builder.RegisterType<CloudRenderer>();

        foreach (var (name, type) in Schemes)
            builder.RegisterType(type).Keyed<IColorScheme>(name);

        builder.RegisterInstance(Random.Shared);

        builder.Register(c => c.ResolveKeyed<IColorScheme>(
            tagSettings.ColorScheme, new TypedParameter(typeof(Color), tagSettings.Color)));
    }
}
