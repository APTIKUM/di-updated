using System.Text;
using FluentAssertions;
using TagsCloud.Text.WordReading;

namespace TagsCloud.Tests.Text.Reading;

[TestFixture]
public class TxtWordReaderTests
{
    private DirectoryInfo _directory = null!;
    private string _path = null!;

    [SetUp]
    public void SetUp()
    {
        _directory = Directory.CreateTempSubdirectory();
        _path = Path.Combine(_directory.FullName, "words.txt");
    }

    [TearDown]
    public void TearDown() => _directory.Delete(recursive: true);

    [TestCaseSource(nameof(ReadWordsCases))]
    public void Read_SplitsTextIntoExpectedWords(string input, string[] expected)
    {
        File.WriteAllText(_path, input, Encoding.UTF8);

        var result = new TxtWordReader().Read(_path);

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