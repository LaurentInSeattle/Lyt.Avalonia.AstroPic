namespace Lyt.Avalonia.AstroPic.Service;

[JsonConverter(typeof(JsonStringEnumConverter<ImageProviderKey>))]
public enum ImageProviderKey
{
    Unknown = 0,

    Personal, 

    Nasa, 
    Bing, 
    EarthView,
    Epic,
    OpenVerse,
}
