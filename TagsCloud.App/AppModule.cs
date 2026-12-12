using Autofac;
using TagsCloud.Core;
using TagsCloud.Rendering;
using TagsCloud.Text;

namespace TagsCloud.App;

public class AppModule(AppSettings settings) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule(new CoreModule(settings.CloudShape, settings.Compact));
        builder.RegisterModule(new TextModule(settings.AllowedWordClasses));
        builder.RegisterModule(new RenderingModule(settings.Tag, settings.Image));

        builder.RegisterInstance(settings.Image);

        builder.RegisterType<TagLayouterBuilder>();
        builder.RegisterType<TagCloudGenerator>();
    }
}
