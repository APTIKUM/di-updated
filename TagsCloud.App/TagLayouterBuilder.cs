using TagsCloud.Core.Layout;
using TagsCloud.Rendering;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.App;

public class TagLayouterBuilder(
    ICloudLayouter layouter,
    FontSizeCalculator fontSizeCalculator,
    TagSizeMeasurer tagSizeMeasurer)
{
    public IReadOnlyList<Tag> Build(IReadOnlyList<WordFrequency> frequencies)
    {
        var minFrequency = frequencies.Min(wf => wf.Frequency);
        var maxFrequency = frequencies.Max(wf => wf.Frequency);

        return frequencies.Select(wf =>
        {
            var fontSize = fontSizeCalculator.Calculate(wf.Frequency, minFrequency, maxFrequency);
            var glyphBounds = tagSizeMeasurer.Measure(wf.Word, fontSize);
            var rect = layouter.PutNextRectangle(glyphBounds.Size);

            return new Tag(wf.Word, rect, fontSize, glyphBounds.Location);
        })
        .ToList();
    }
}
