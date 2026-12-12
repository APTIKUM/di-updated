using FluentAssertions;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Tests.Text.Processing;

[TestFixture]
public class WordFrequencyCounterTests
{
    private WordFrequencyCounter _counter;

    [OneTimeSetUp]
    public void SetUp() => _counter = new WordFrequencyCounter();

    [Test]
    public void CountFrequencies_ShouldReturnCorrectFrequencies()
    {
        var words = new[] { "apple", "banana", "apple", "orange", "banana", "apple" };
        var expectedFrequencies = new List<WordFrequency>
        {
            new("apple", 3),
            new("banana", 2),
            new("orange", 1)
        };

        var result = _counter.Count(words);

        result.Should().BeEquivalentTo(expectedFrequencies);
    }
}