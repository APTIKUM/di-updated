using Autofac;
using TagsCloud.Text.MorphAnalysis;
using TagsCloud.Text.WordProcessing;
using TagsCloud.Text.WordReading;

namespace TagsCloud.Text;

public class TextModule(IReadOnlySet<PartOfSpeech> allowedPartsOfSpeech) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TxtWordReader>().Keyed<IWordReader>(".txt");
        builder.RegisterType<DocumentReader>().As<IDocumentReader>();

        builder.RegisterType<PullentiAnalyzer>().As<IMorphAnalyzer>().SingleInstance();
        builder.RegisterDecorator<CachedMorphAnalyzer, IMorphAnalyzer>();

        builder.Register(c => new PartOfSpeechFilter(
                c.Resolve<IMorphAnalyzer>(), allowedPartsOfSpeech))
            .As<IWordProcessingStep>();
        builder.RegisterType<LemmaStep>().As<IWordProcessingStep>();
        builder.RegisterType<LowerCaseStep>().As<IWordProcessingStep>();

        builder.RegisterType<WordProcessor>();
        builder.RegisterType<WordFrequencyCounter>();
    }
}
