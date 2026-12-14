using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TagsCloud.Core.PlacementPointSource;
using TagsCloud.Rendering.Coloring;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Web.Pages;

public class CloudForm
{
    [FromForm(Name = "text_file")]
    public IFormFile? File { get; set; }

    public CloudShape Shape { get; set; } = CloudShape.Round;
    public ColorScheme ColorScheme { get; set; } = ColorScheme.Single;
    public string TagColor { get; set; } = "#000000";
    public string BackgroundColor { get; set; } = "#FFFFFF";
    public bool UseCompact { get; set; }
    public string FontFamily { get; set; } = "Arial";
    public PartOfSpeech[] AllowedWordClasses { get; set; } = [];

    [Range(1, 120)]
    public int MinFontSize { get; set; } = 12;

    [Range(1, 120)]
    public int MaxFontSize { get; set; } = 60;

    [Range(0, 100)]
    public int Padding { get; set; } = 10;

    [Range(0, 100)]
    public int TagGap { get; set; } = 10;
}
