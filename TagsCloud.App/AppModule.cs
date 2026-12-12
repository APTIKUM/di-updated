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
        builder.RegisterModule(new RenderingModule(settings.ColorScheme, settings.TagColor));

        builder.RegisterInstance(settings.Image);
        builder.RegisterInstance(settings.Tag);

        builder.RegisterType<TagLayouterBuilder>();
        builder.RegisterType<TagCloudGenerator>();
    }
}
