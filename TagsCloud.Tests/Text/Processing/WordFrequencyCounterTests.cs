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
    public void Count_MultipleOccurrences_ReturnsCorrectFrequencies()
    {
        var words = new[] { "apple", "banana", "apple", "orange", "banana", "apple" };
        var expected = new[]
        {
            new WordFrequency("apple", 3),
            new WordFrequency("banana", 2),
            new WordFrequency("orange", 1)
        };

        var result = _counter.Count(words);

        result.Should().BeEquivalentTo(expected);
    }

    [Test]
    public void Count_DifferentFrequencies_OrdersByFrequencyDescending()
    {
        var words = new[] { "orange", "banana", "apple", "banana", "apple", "apple" };

        var result = _counter.Count(words);

        result.Should().BeInDescendingOrder(x => x.Frequency);
    }
}