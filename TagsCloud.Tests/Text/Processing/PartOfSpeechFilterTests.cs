using FakeItEasy;
using FluentAssertions;
using TagsCloud.Text.MorphAnalysis;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Tests.Text.Processing;

[TestFixture]
public class PartOfSpeechFilterTests
{
    private IMorphAnalyzer _analyzer;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _analyzer = A.Fake<IMorphAnalyzer>();
        A.CallTo(() => _analyzer.Analyze("бежать")).Returns(new WordInfo("бежать", PartOfSpeech.Verb));
        A.CallTo(() => _analyzer.Analyze("дом")).Returns(new WordInfo("дом", PartOfSpeech.Noun));
        A.CallTo(() => _analyzer.Analyze("я")).Returns(new WordInfo("я", PartOfSpeech.Pronoun));
    }

    [Test]
    public void Process_ReturnsOnlyAllowedPartOfSpeech()
    {
        var filter = new PartOfSpeechFilter(_analyzer, new HashSet<PartOfSpeech> { PartOfSpeech.Verb, PartOfSpeech.Pronoun });

        var result = filter.Process(["бежать", "дом", "я"]);

        result.Should().Equal("бежать", "я");
    }

    [Test]
    public void Process_EmptyAllowedPartsOfSpeech_ReturnEmpty()
    {
        var filter = new PartOfSpeechFilter(_analyzer,  new HashSet<PartOfSpeech>());

        var result = filter.Process(["бежать", "дом", "я" ]);

        result.Should().BeEmpty();
    }
}