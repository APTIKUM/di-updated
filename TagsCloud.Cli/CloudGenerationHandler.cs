using SixLabors.ImageSharp;
using TagsCloud.App;

namespace TagsCloud.Cli;

internal static class CloudGenerationHandler
{
    public static void Generate(FileInfo input, FileInfo output, AppSettings settings)
    {
        using var stream = input.OpenRead();

        using var image = TagCloudApplication.Generate(stream, input.Extension, settings);

        output.Directory?.Create();
        image.Save(output.FullName);

        Console.WriteLine(output.FullName);
    }
}