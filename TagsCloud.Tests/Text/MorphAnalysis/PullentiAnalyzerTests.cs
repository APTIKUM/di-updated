using FluentAssertions;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Tests.Text.MorphAnalysis;

[TestFixture]
public class PullentiAnalyzerTests
{
    private PullentiAnalyzer _analyzer;

    [SetUp]
    public void SetUp()
    {
        _analyzer = new PullentiAnalyzer();
    }

    [TestCase("красивый", PartOfSpeech.Adjective)]
    [TestCase("вчера", PartOfSpeech.Adverb)]
    [TestCase("и", PartOfSpeech.Conjunction)]
    [TestCase("бег", PartOfSpeech.Noun)]
    [TestCase("над", PartOfSpeech.Preposition)]
    [TestCase("он", PartOfSpeech.Pronoun)]
    [TestCase("бегать", PartOfSpeech.Verb)]
    [TestCase("зачем", PartOfSpeech.Undefined)]
    [TestCase("", PartOfSpeech.Undefined)]
    public void Analyze_ShouldReturnCorrectWordClass(string word, PartOfSpeech expectedClass)
    {
        var result = _analyzer.Analyze(word);

        result.Class.Should().Be(expectedClass);
    }

    [TestCase("красивый", "красивый")]
    [TestCase("красивая", "красивая")]
    [TestCase("кота", "кот")]
    [TestCase("коту", "кот")]
    [TestCase("котом", "кот")]
    [TestCase("тетрадью", "тетрадь")]
    [TestCase("бегут", "бежать")]
    [TestCase("читала", "читать")]
    public void Analyze_ShouldReturnCorrectLemma(string word, string expectedLemma)
    {
        var result = _analyzer.Analyze(word);

        result.Lemma.Should().BeEquivalentTo(expectedLemma);
    }
}
