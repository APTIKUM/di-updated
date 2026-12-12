using System.CommandLine;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.App;
using TagsCloud.Rendering;

namespace TagsCloud.Cli;

internal static class CliCommand
{
    public static int Invoke(string[] args, Action<FileInfo, FileInfo, AppSettings> run)
    {
        var options = new CliOptions();
        var command = new RootCommand("Генератор облака слов")
        {
            options.Input, options.Output, options.Font, options.Scheme, options.Background, options.Color,
            options.MinFontSize, options.MaxFontSize, options.Padding, options.AllowedWordClasses, options.TagGap,
            options.Shape, options.Compact
        };

        command.SetAction(result => Execute(result, options, run));
        return command.Parse(args).Invoke();
    }

    private static int Execute(ParseResult result, CliOptions options, Action<FileInfo, FileInfo, AppSettings> run)
    {
        try
        {
            var inputFile = result.GetValue(options.Input)!;
            var outputFile = result.GetValue(options.Output)!;

            if (!inputFile.Exists)
                throw new FileNotFoundException($"Файл не найден: {inputFile.FullName}");

            var settings = new AppSettings(
                Compact: result.GetValue(options.Compact)!,
                CloudShape: result.GetValue(options.Shape)!,
                Tag: new TagSettings(
                    result.GetValue(options.Font)!,
                    result.GetValue(options.MinFontSize)!,
                    result.GetValue(options.MaxFontSize)!,
                    result.GetValue(options.TagGap)!),

                Image: new ImageSettings(
                    result.GetValue(options.Padding)!,
                    Background: Color.ParseHex(result.GetValue(options.Background)!)),

                AllowedWordClasses: result.GetValue(options.AllowedWordClasses)!.ToHashSet(),

                ColorScheme: result.GetValue(options.Scheme)!,

                TagColor: Color.ParseHex(result.GetValue(options.Color)!));

            if (!SystemFonts.TryGet(settings.Tag.FontFamily, out _))
                throw new ArgumentException($"Шрифт не установлен: {settings.Tag.FontFamily}");

            run(inputFile, outputFile, settings);

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);

            return 1;
        }
    }
}
