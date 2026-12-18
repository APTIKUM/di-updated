using SixLabors.ImageSharp;
using Autofac;
using TagsCloud.Core.Compact;
using TagsCloud.Core.Layout;
using TagsCloud.Core.PlacementPointSource;
using TagsCloud.Options;

namespace TagsCloud.Core;

public class CoreModule(string cloudShape, bool compact) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(_ => Point.Empty);

        builder.RegisterType(OptionCatalog<IPlacementPointSource>.GetImplementation(cloudShape))
            .As<IPlacementPointSource>();

        builder.RegisterType<NoRectangleCompactor>().Keyed<IRectangleCompactor>(false);
        builder.RegisterType<RectangleCompactor>().Keyed<IRectangleCompactor>(true);

        builder.Register(c => c.ResolveKeyed<IRectangleCompactor>(compact));

        builder.RegisterType<CloudLayouter>().As<ICloudLayouter>();
    }
}
