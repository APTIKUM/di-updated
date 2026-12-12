using TagsCloud.Core.PlacementPointSource;
using TagsCloud.Rendering;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.App;

public record AppSettings(
    bool Compact,
    CloudShape CloudShape,
    TagSettings Tag,
    ImageSettings Image,
    IReadOnlySet<PartOfSpeech> AllowedWordClasses);