using Autofac.Features.Indexed;

namespace TagsCloud.Text.WordReading;

public interface IDocumentReader
{
    IEnumerable<string> Read(Stream stream, string extension);
}

public class DocumentReader(IIndex<string, IWordReader> readers) : IDocumentReader
{
    public IEnumerable<string> Read(Stream stream, string extension)
    {
        var key = extension.ToLowerInvariant();

        return readers.TryGetValue(key, out var reader)
            ? reader.Read(stream)
            : throw new NotSupportedException($"File extension {extension} is not supported");
    }
}