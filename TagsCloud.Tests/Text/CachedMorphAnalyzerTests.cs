using FakeItEasy;
using FluentAssertions;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Tests.Text;

[TestFixture]
public class CachedMorphAnalyzerTests
{
    private CachedMorphAnalyzer _cachedAnalyzer;
    private IMorphAnalyzer _analyzer;

    [SetUp]
    public void SetUp()
    {
        _analyzer = A.Fake<IMorphAnalyzer>();
        _cachedAnalyzer = new CachedMorphAnalyzer(_analyzer);
    }

    [Test]
    public void Analyze_SameWordTwice_CallsInnerAnalyzerOnce()
    {
        var expected = new WordInfo("бежать", PartOfSpeech.Verb);

        A.CallTo(() => _analyzer.Analyze("бежать"))
            .Returns(new WordInfo("бежать", PartOfSpeech.Verb));

        var result1 = _cachedAnalyzer.Analyze("бежать");
        var result2 = _cachedAnalyzer.Analyze("бежать");

        result1.Should().Be(expected);
        result2.Should().Be(expected);
        A.CallTo(() => _analyzer.Analyze("бежать")).MustHaveHappenedOnceExactly();
    }

    [Test]
    public void Analyze_DifferentWords_ReturnResultsForEach()
    {
        var expected1 = new WordInfo("бежать", PartOfSpeech.Verb);
        var expected2 = new WordInfo("дом", PartOfSpeech.Noun);

        A.CallTo(() => _analyzer.Analyze("бежать"))
            .Returns(new WordInfo("бежать", PartOfSpeech.Verb));
        A.CallTo(() => _analyzer.Analyze("дом"))
            .Returns(new WordInfo("дом", PartOfSpeech.Noun));

        _cachedAnalyzer.Analyze("бежать").Should().Be(expected1);
        _cachedAnalyzer.Analyze("дом").Should().Be(expected2);
    }
}