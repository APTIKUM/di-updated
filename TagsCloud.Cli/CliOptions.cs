using System.CommandLine;
using System.CommandLine.Parsing;
using SixLabors.Fonts;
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
            Path.Combine(AppContext.BaseDirectory, "CloudExamples", $"{Guid.NewGuid()}.png")))
    };

    public Option<FontFamily> Font { get; } = new("--font")
    {
        Description = "Название установленного шрифта, например Arial, Georgia или \"Times New Roman\".",
        DefaultValueFactory = result => ResolveFont("Arial", result),
        CustomParser = result => ResolveFont(result.Tokens[0].Value, result)
    };

    public Option<bool> Compact { get; } = new("--compact")
    {
        Description = "Использовать компактный режим.",
        DefaultValueFactory = _ => false
    };

    public Option<bool> AutoSize { get; } = new("--auto-size")
    {
        Description = "Использовать автоматический размер изображения.",
        DefaultValueFactory = _ => false
    };

    public Option<CloudShape> Shape { get; } = EnumOption(
        "--shape",
        "Форма облака тегов.",
        CloudShape.Round
    );

    public Option<ColorScheme> Scheme { get; } = EnumOption(
        "--scheme",
        "Цветовая схема.",
        ColorScheme.Single);

    public Option<Color> Background { get; } = ColorOption(
        "--background",
        "Цвет фона в HEX.",
        Color.White);

    public Option<Color> TagColor { get; } = ColorOption(
        "--color",
        "Цвет текста в HEX для single и shade.",
        Color.Black);

    public Option<PartOfSpeech[]> AllowedWordClasses { get; } = EnumArrayOption(
            "--allowed-word-classes",
            "Части речи через пробел, например Noun Adjective.",
            [
                PartOfSpeech.Noun,
                PartOfSpeech.Proper,
                PartOfSpeech.Adjective,
                PartOfSpeech.Verb,
                PartOfSpeech.Adverb
            ]);

    public Option<int> RareWordFontSize { get; } = PositiveIntOption(
        "--rare-word-font-size",
        "Размер шрифта для самых редких слов.",
        16);

    public Option<int> FrequentWordFontSize { get; } = PositiveIntOption(
        "--frequent-word-font-size",
        "Размер шрифта для самых частых слов.",
        64);

    public Option<int> Height { get; } = PositiveIntOption(
        "--height",
        "Высота изображения.",
        600);

    public Option<int> Width { get; } = PositiveIntOption(
        "--width",
        "Ширина изображения.",
        600);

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

    private static Option<TEnum> EnumOption<TEnum>(string name, string description, TEnum defaultValue)
        where TEnum : struct, Enum
        => new(name)
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue,
            CustomParser = result =>
            {
                if (result.Tokens.Count == 1
                    && TryParseDefinedEnum<TEnum>(result.Tokens[0].Value, out var value))
                    return value;

                result.AddError($"Для {name} укажите одно из значений: {string.Join(", ", Enum.GetNames<TEnum>())}.");
                return default;
            }
        };

    private static Option<TEnum[]> EnumArrayOption<TEnum>(
        string name,
        string description,
        TEnum[] defaultValue)
        where TEnum : struct, Enum
    {
        return new Option<TEnum[]>(name)
        {
            Description = description,
            Arity = ArgumentArity.OneOrMore,
            AllowMultipleArgumentsPerToken = true,
            DefaultValueFactory = _ => defaultValue,
            CustomParser = result =>
            {
                var values = new List<TEnum>();

                foreach (var token in result.Tokens)
                {
                    if (TryParseDefinedEnum<TEnum>(token.Value, out var value))
                    {
                        values.Add(value);
                    }
                    else
                    {
                        result.AddError(
                            $"Недопустимое значение '{token.Value}'. " +
                            $"Допустимые значения: " +
                            string.Join(", ", Enum.GetNames<TEnum>()));
                    }
                }

                return values.ToArray();
            }
        };
    }

    private static bool TryParseDefinedEnum<TEnum>(
        string token,
        out TEnum value)
        where TEnum : struct, Enum
    {
        return Enum.TryParse(token, ignoreCase: true, out value)
               && Enum.IsDefined(value);
    }

    private static FontFamily ResolveFont(string name, ArgumentResult result)
    {
        if (SystemFonts.TryGet(name, out var family))
            return family;

        result.AddError($"Шрифт не установлен: {name} (опция --font).");
        return default;
    }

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
