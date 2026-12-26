namespace Lyt.Avalonia.AstroPic.Service;

[JsonConverter(typeof(JsonStringEnumConverter<MediaType>))]
public enum MediaType
{
    Image,
    Video,
}
