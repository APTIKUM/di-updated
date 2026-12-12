using SixLabors.ImageSharp;
using TagsCloud.Rendering;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.App;

public record AppSettings(
    bool Compact,
    string CloudShape,
    TagSettings Tag,
    ImageSettings Image,
    IReadOnlySet<PartOfSpeech> AllowedWordClasses,
    string ColorScheme,
    Color TagColor);