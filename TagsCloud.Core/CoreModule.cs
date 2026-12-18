using SixLabors.ImageSharp;
using Autofac;
using TagsCloud.Core.Compact;
using TagsCloud.Core.Layout;
using TagsCloud.Core.PlacementPointSource;

namespace TagsCloud.Core;

public class CoreModule(CloudShape cloudShape, bool compact) : Module
{
    private static readonly Dictionary<CloudShape, Type> Shapes = new()
    {
        [CloudShape.Round] = typeof(RoundSpiral),
        [CloudShape.Rectangular] = typeof(RectangularSpiral),
        [CloudShape.Heart] = typeof(HeartSpiral),
        [CloudShape.Galaxy] = typeof(GalaxySpiral),
    };

    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(_ => Point.Empty);

        foreach (var (name, type) in Shapes)
            builder.RegisterType(type).Keyed<IPlacementPointSource>(name);

        builder.Register(c => c.ResolveKeyed<IPlacementPointSource>(cloudShape));

        builder.RegisterType<NoRectangleCompactor>().Keyed<IRectangleCompactor>(false);
        builder.RegisterType<RectangleCompactor>().Keyed<IRectangleCompactor>(true);

        builder.Register(c => c.ResolveKeyed<IRectangleCompactor>(compact));

        builder.RegisterType<CloudLayouter>().As<ICloudLayouter>();
    }
}
