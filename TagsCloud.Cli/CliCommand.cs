using System.CommandLine;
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
            options.Input, options.Output, options.Font, options.Scheme, options.Background, options.TagColor,
            options.RareWordFontSize, options.FrequentWordFontSize, options.Height, options.Width, options.AllowedWordClasses,
            options.AutoSize, options.TagGap, options.Shape, options.Compact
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
                result.GetValue(options.Compact)!,
                result.GetValue(options.Shape)!,

                new TagSettings(
                    result.GetValue(options.Font),
                    result.GetValue(options.Scheme)!,
                    result.GetValue(options.TagColor),
                    result.GetValue(options.RareWordFontSize)!,
                    result.GetValue(options.FrequentWordFontSize)!,
                    result.GetValue(options.TagGap)!),

                new ImageSettings(result.GetValue(options.Background),
                    new Size(result.GetValue(options.Width)!, result.GetValue(options.Height)!),
                    result.GetValue(options.AutoSize)!),

                result.GetValue(options.AllowedWordClasses)!.ToHashSet());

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
