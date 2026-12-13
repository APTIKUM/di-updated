using System.CommandLine;
using SixLabors.ImageSharp;
using TagsCloud.Core.PlacementPointSource;
using TagsCloud.Rendering.Coloring;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Cli;

internal sealed class CliOptions
{
    public Option<FileInfo> Input { get; } = new("--input")
    {
        Required = true,
        Description = "Исходный текстовый файл (.txt)."
    };

    public Option<FileInfo> Output { get; } = new("--output")
    {
        Description = "Путь к изображению.",
        DefaultValueFactory = _ => new FileInfo(Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory,
                "..", "..", "..", "..", "CloudExamples", $"{Guid.NewGuid()}.png")))
    };

    public Option<string> Font { get; } = new("--font")
    {
        Description = "Название установленного шрифта.",
        DefaultValueFactory = _ => "Arial"
    };

    public Option<bool> Compact { get; } = new("--compact")
    {
        Description = "Использовать компактный режим.",
        DefaultValueFactory = _ => false
    };

    public Option<CloudShape> Shape { get; } = new("--shape")
    {
        Description = "Форма облака тегов.",
        DefaultValueFactory = _ => CloudShape.Round
    };

    public Option<ColorScheme> Scheme { get; } = new("--scheme")
    {
        Description = "Цветовая схема.",
        DefaultValueFactory = _ => ColorScheme.Single
    };

    public Option<Color> Background { get; } = ColorOption("--background", "Цвет фона в HEX.", Color.White);

    public Option<Color> TagColor { get; } = ColorOption("--color", "Цвет текста в HEX для single и shade.", Color.Black);

    public Option<int> MinFontSize { get; } = PositiveIntOption(
        "--min-font-size",
        "Минимальный размер шрифта.",
        16);

    public Option<PartOfSpeech[]> AllowedWordClasses { get; } = new("--allowed-word-classes")
    {
        Description = "Части речи через пробел, например Noun Adjective.",
        Arity = ArgumentArity.OneOrMore,
        AllowMultipleArgumentsPerToken = true,
        DefaultValueFactory = _ =>
            [PartOfSpeech.Noun, PartOfSpeech.Proper, PartOfSpeech.Adjective, PartOfSpeech.Verb, PartOfSpeech.Adverb]
    };

    public Option<int> MaxFontSize { get; } = PositiveIntOption(
        "--max-font-size",
        "Максимальный размер шрифта.",
        64);

    public Option<int> Padding { get; } = PositiveIntOption(
        "--padding",
        "Отступ от края изображения.",
        16);

    public Option<int> TagGap { get; } = PositiveIntOption(
        "--tag-gap",
        "Расстояние между тегами.",
        0,
        0);

    private static Option<int> PositiveIntOption(string name, string description, int defaultValue, int minValue = 1)
        => new(name)
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue,
            Validators =
            {
                result =>
                {
                    if (result.GetValueOrDefault<int>() < minValue)
                        result.AddError($"{name} должен быть больше или равен {minValue}.");
                }
            }
        };

    private static Option<Color> ColorOption(string name, string description, Color defaultValue)
        => new(name)
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue,
            CustomParser = result =>
            {
                if (result.Tokens.Count == 1 &&
                    Color.TryParseHex(result.Tokens[0].Value, out var color))
                    return color;

                result.AddError($"Для {name} укажите цвет в HEX, например #FF0000.");

                return default;
            }
        };
}
