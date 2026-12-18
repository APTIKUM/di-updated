using System.Diagnostics;
using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TagsCloud.Tests.Cli;

public class CliTests
{
    private DirectoryInfo _directory = null!;

    [SetUp]
    public void SetUp() => _directory = Directory.CreateTempSubdirectory();

    [TearDown]
    public void TearDown() => _directory.Delete(recursive: true);

    [TestCase("cloud.png", "PNG")]
    [TestCase("cloud.jpg", "JPEG")]
    [TestCase("cloud.bmp", "BMP")]
    public void OutputExtension_SelectsImageFormat(string fileName, string format)
    {
        var output = Path.Combine(_directory.FullName, fileName);
        var (exitCode, error) = RunCli(["кот", "кот", "собака"], output);

        exitCode.Should().Be(0, because: error);
        using var image = Image.Load(output);
        image.Metadata.DecodedImageFormat!.Name.Should().Be(format);
    }

    [Test]
    public void CustomOptions_DrawRedWordsInDifferentShadesOnBlueBackground()
    {
        var output = Path.Combine(_directory.FullName, "cloud.png");
        var (exitCode, error) = RunCli(["кот", "собака", "лиса"], output, "--scheme", "shade",
            "--background", "0000FF", "--color", "FF0000", "--rare-word-font-size", "48");

        exitCode.Should().Be(0, because: error);
        using var image = Image.Load<Rgba32>(output);
        image[0, 0].Should().Be(new Rgba32(0, 0, 255));

        var pixels = new Rgba32[image.Width * image.Height];
        image.CopyPixelDataTo(pixels);
        pixels.Should().Contain(new Rgba32(255, 0, 0));
        pixels.Should().Contain(pixel => pixel.R == 255 && pixel.G > 0 && pixel.G == pixel.B);
    }

    [Test]
    public void AllWordsFilteredOut_ReportsErrorAndCreatesNoImage()
    {
        var output = Path.Combine(_directory.FullName, "cloud.png");
        var (exitCode, error) = RunCli(["и", "в", "на"], output, "--allowed-word-classes", "Noun");

        exitCode.Should().Be(1);
        error.Should().Contain("No words left");
        File.Exists(output).Should().BeFalse();
    }

    [TestCase("--background", "#XYZ123")]
    [TestCase("--color", "red")]
    public void InvalidHexColor_ReportsOptionAndCreatesNoImage(string option, string value)
    {
        var output = Path.Combine(_directory.FullName, "cloud.png");
        var (exitCode, error) = RunCli(["кот"], output, option, value);

        exitCode.Should().Be(1);
        error.Should().Contain(option).And.Contain("HEX");
        File.Exists(output).Should().BeFalse();
    }

    private (int ExitCode, string Error) RunCli(string[] words, string output, params string[] options)
    {
        var inputPath = Path.Combine(_directory.FullName, "words.txt");
        File.WriteAllLines(inputPath, words);

        var start = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardError = true,
            ArgumentList = {
                Path.Combine(AppContext.BaseDirectory, "TagsCloud.Cli.dll"),
                "--input", inputPath,
                "--output", output }
        };

        foreach (var option in options)
            start.ArgumentList.Add(option);

        using var process = Process.Start(start)!;
        var errorTask = process.StandardError.ReadToEndAsync();

        var exitedInTime = process.WaitForExit(60_000);

        if (!exitedInTime)
            process.Kill(entireProcessTree: true);

        exitedInTime.Should().BeTrue("the CLI should finish within 60 seconds");

        return (process.ExitCode, errorTask.Result);
    }
}
