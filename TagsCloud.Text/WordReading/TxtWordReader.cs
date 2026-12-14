namespace TagsCloud.Text.WordReading;

public interface IWordReader
{
    IEnumerable<string> Read(Stream stream);
}

public class TxtWordReader : IWordReader
{
    public IEnumerable<string> Read(Stream stream)
    {
        using var reader = new StreamReader(stream, leaveOpen: true);

        while (reader.ReadLine() is { } line)
            foreach (var word in WordSplitter.SplitIntoWords(line))
                yield return word;
    }
}