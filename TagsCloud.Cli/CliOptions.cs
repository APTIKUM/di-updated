using System.CommandLine;
using TagsCloud.App;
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

    public Option<string> Shape { get; } = new Option<string>("--shape")
    {
        Description = "Форма облака тегов.",
        DefaultValueFactory = _ => TagCloudApplication.DefaultShape
    }
    .AcceptOnlyFromAmong(TagCloudApplication.ShapeNames.ToArray());

    public Option<ColorScheme> Scheme { get; } = new("--scheme")
    {
        Description = "Цветовая схема.",
        DefaultValueFactory = _ => ColorScheme.Single
    };

    public Option<string> Background { get; } = new("--background")
    {
        Description = "Цвет фона в HEX.",
        DefaultValueFactory = _ => "#FFFFFF"
    };

    public Option<string> Color { get; } = new("--color")
    {
        Description = "Цвет текста в HEX для single и shade.",
        DefaultValueFactory = _ => "#000000"
    };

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

    public Option<int> TagGap { get; } = new ("--tag-gap")
    {
        Description = "Расстояние между тегами.",
        DefaultValueFactory = _ => 20,
    };

    private static Option<int> PositiveIntOption(string name, string description, int defaultValue)
        => new(name)
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue,
            Validators =
            {
                result =>
                {
                    if (result.GetValueOrDefault<int>() <= 0)
                        result.AddError($"{name} должен быть больше 0.");
                }
            }
        };
}
