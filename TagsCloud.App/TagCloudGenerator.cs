using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.App.Exceptions;
using TagsCloud.Rendering;
using TagsCloud.Text.WordProcessing;
using TagsCloud.Text.WordReading;

namespace TagsCloud.App;

public class TagCloudGenerator(
    IDocumentReader documentReader,
    WordProcessor wordProcessor,
    WordFrequencyCounter frequencyCounter,
    TagLayouterBuilder layouterBuilder,
    CloudRenderer renderer)
{
    public Image<Rgba32> Generate(Stream input, string extension)
    {
        var words = wordProcessor.Process(documentReader.Read(input, extension));
        var frequencies = frequencyCounter.Count(words);

        if (frequencies.Count == 0)
            throw new TagCloudException("No words left to draw after processing the text.");

        var tags = layouterBuilder.Build(frequencies);

        return renderer.Render(tags);
    }
}