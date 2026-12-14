using System.Text;
using FluentAssertions;
using TagsCloud.Text.WordReading;

namespace TagsCloud.Tests.Text.Reading;

[TestFixture]
public class TxtWordReaderTests
{

    [TestCaseSource(nameof(ReadWordsCases))]
    public void Read_SplitsTextIntoExpectedWords(string input, string[] expected)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(input));

        var result = new TxtWordReader().Read(stream);

        result.Should().Equal(expected);
    }

    private static IEnumerable<TestCaseData> ReadWordsCases()
    {
        yield return new TestCaseData("time\nwater\nword", new[] { "time", "water", "word" })
            .SetName("Words split by newline");

        yield return new TestCaseData("  time  \r\n\r\n  water  ", new[] { "time", "water" })
            .SetName("Spaces, empty lines and windows line endings");

        yield return new TestCaseData("\n\n", Array.Empty<string>())
            .SetName("Only empty lines");

        yield return new TestCaseData("Some, words.\none - two.", new[] { "Some", "words", "one", "two" })
            .SetName("Punctuation");

        yield return new TestCaseData("кто-то don't", new[] { "кто-то", "don't" })
            .SetName("Hyphen and apostrophe inside word");

        yield return new TestCaseData("time\ntime", new[] { "time", "time" })
            .SetName("Duplicates are kept");
    }
}