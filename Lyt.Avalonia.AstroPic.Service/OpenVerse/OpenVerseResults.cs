namespace Lyt.Avalonia.AstroPic.Service.OpenVerse;

public class OpenVerseResults
{
    [JsonPropertyName("results")]
    public List<OpenVersePicture> OpenVersePictures { get; init; } = [];
}
