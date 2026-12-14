using SixLabors.ImageSharp;
using TagsCloud.App;
using TagsCloud.Cli;

return CliCommand.Invoke(args, Generate);

static void Generate(FileInfo input, FileInfo output, AppSettings settings)
{
    using var stream = File.OpenRead(input.FullName);
    using var image = TagCloudApplication.Generate(stream, Path.GetExtension(input.FullName), settings);

    output.Directory?.Create();
    image.Save(output.FullName);

    Console.WriteLine(output.FullName);
}
