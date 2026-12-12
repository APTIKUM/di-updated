using Autofac;
using FluentAssertions;
using TagsCloud.Text;
using TagsCloud.Text.MorphAnalysis;
using TagsCloud.Text.WordProcessing;
using TagsCloud.Text.WordReading;

namespace TagsCloud.Tests.Text;

[TestFixture, Category("Integration")]
public class TextModuleIntegrationTests
{
    private DirectoryInfo _directory = null!;

    [SetUp]
    public void SetUp() => _directory = Directory.CreateTempSubdirectory();

    [TearDown]
    public void TearDown() => _directory.Delete(true);

    [Test]
    public void Pipeline_EmptyFile_ReturnsEmpty()
    {
        var allPartsOfSpeech = Enum.GetValues<PartOfSpeech>();
        using var container = BuildContainer(allPartsOfSpeech);

        var actual = Run(container);

        actual.Should().BeEmpty();
    }

    [Test]
    public void Pipeline_NoWordsMatchFilter_ReturnsEmpty()
    {
        using var container = BuildContainer(PartOfSpeech.Noun);

        var actual = Run(container, "в", "над", "бежать", "круто", "завтра");

        actual.Should().BeEmpty();
    }

    [TestCaseSource(nameof(CountsAllowedWordsByLemmaCases))]
    public void Pipeline_CountsAllowedWordsByLemma(
        string[] words,
        PartOfSpeech[] allowedPartsOfSpeech,
        WordFrequency[] expected)
    {
        using var container = BuildContainer(allowedPartsOfSpeech);

        var actual = Run(container, words);

        actual.Should().Equal(expected);
    }

    private static IEnumerable<TestCaseData> CountsAllowedWordsByLemmaCases()
    {
        yield return new TestCaseData(
                new[] { "Кот", "и", "кота", "над", "котом", "тетрадью" },
                new[] { PartOfSpeech.Noun },
                new[]
                {
                    new WordFrequency("кот", 3),
                    new WordFrequency("тетрадь", 1)
                })
            .SetName("Nouns only");

        yield return new TestCaseData(
                new[] { "красивый", "кот", "прыгать", "и", "убегать", "должен", "уметь" },
                new[] { PartOfSpeech.Verb },
                new[]
                {
                    new WordFrequency("прыгать", 1),
                    new WordFrequency("убегать", 1),
                    new WordFrequency("уметь", 1)
                })
            .SetName("Verbs only");

        yield return new TestCaseData(
                new[] { "кот", "кота", "котом", "красивый", "тетрадью" },
                new[] { PartOfSpeech.Noun, PartOfSpeech.Adjective },
                new[]
                {
                    new WordFrequency("кот", 3),
                    new WordFrequency("красивый", 1),
                    new WordFrequency("тетрадь", 1)
                })
            .SetName("Nouns and adjectives");
    }

    private static IContainer BuildContainer(params PartOfSpeech[] partsOfSpeech)
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new TextModule(partsOfSpeech.ToHashSet()));

        return builder.Build();
    }

    private IReadOnlyList<WordFrequency> Run(IContainer container, params string[] lines)
    {
        var path = WriteFile(lines);

        var words = container.Resolve<IWordReader>().Read(path);
        var processedWords = container.Resolve<WordProcessor>().Process(words);

        return container.Resolve<WordFrequencyCounter>().Count(processedWords);
    }

    private string WriteFile(params string[] lines)
    {
        const string fileName = "words.txt";

        var path = Path.Combine(_directory.FullName, fileName);
        File.WriteAllLines(path, lines);

        return path;
    }
}
