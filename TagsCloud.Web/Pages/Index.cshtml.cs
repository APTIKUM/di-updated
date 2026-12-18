using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using TagsCloud.App;
using TagsCloud.App.Exceptions;
using TagsCloud.Rendering;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Web.Pages;

public class IndexModel : PageModel
{
    public static string PartOfSpeechLabel(PartOfSpeech part) => part switch
    {
        PartOfSpeech.Adjective => "Прилагательные",
        PartOfSpeech.Adverb => "Наречия",
        PartOfSpeech.Conjunction => "Союзы",
        PartOfSpeech.Noun => "Существительные",
        PartOfSpeech.Preposition => "Предлоги",
        PartOfSpeech.Pronoun => "Местоимения",
        PartOfSpeech.Proper => "Имена собственные",
        PartOfSpeech.Verb => "Глаголы",
        PartOfSpeech.Undefined => "Другое",
        _ => part.ToString()
    };

    public IActionResult OnPost([FromForm] CloudForm form)
    {
        var file = form.File;
        if (file is null || file.Length == 0 ||
            !string.Equals(Path.GetExtension(file.FileName), ".txt", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Выберите непустой TXT-файл.");

        if (form.AllowedWordClasses.Length == 0 ||
            ModelState[nameof(CloudForm.AllowedWordClasses)]?.Errors.Count > 0)
            return BadRequest("Выберите хотя бы одну часть речи из списка.");

        if (!ModelState.IsValid)
            return BadRequest("Проверьте параметры облака: размер шрифта от 1 до 120, отступы от 0 до 100.");

        if (!Color.TryParseHex(form.TagColor, out var tagColor) ||
            !Color.TryParseHex(form.BackgroundColor, out var backgroundColor))
            return BadRequest("Проверьте цвет слов и цвет фона.");

        if (!SystemFonts.TryGet(form.FontFamily, out var font))
            return BadRequest("Выбранный шрифт не установлен на сервере.");

        var settings = new AppSettings(
            form.UseCompact,

            form.Shape,

            new TagSettings(
                font,
                form.ColorScheme,
                tagColor,
                form.RareWordFontSize,
                form.FrequentWordFontSize,
                form.TagGap),

            new ImageSettings(
                backgroundColor,
                new Size(form.ImageWidth, form.ImageHeight),
                form.ImageAutoSize),

            form.AllowedWordClasses.ToHashSet());

        try
        {
            using var input = file.OpenReadStream();
            using var image = TagCloudApplication.Generate(input, ".txt", settings);
            using var png = new MemoryStream();
            image.SaveAsPng(png);
            return File(png.ToArray(), "image/png");
        }
        catch (TagCloudException)
        {
            return BadRequest("В тексте нет слов для облака.");
        }
    }
}
