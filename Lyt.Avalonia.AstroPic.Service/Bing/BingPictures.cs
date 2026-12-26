namespace Lyt.Avalonia.AstroPic.Service.Bing;

public class BingPictures
{
    [JsonPropertyName("images")]
    public required List<BingPicture> BingPictureList { get; init; }
}
