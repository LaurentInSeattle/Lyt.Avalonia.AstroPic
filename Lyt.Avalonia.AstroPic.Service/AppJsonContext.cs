namespace Lyt.Avalonia.AstroPic.Service;

[JsonSourceGenerationOptions(
    WriteIndented = true,
    AllowTrailingCommas = true,
    IgnoreReadOnlyProperties = true,
    IgnoreReadOnlyFields = true,
    ReferenceHandler = JsonKnownReferenceHandler.IgnoreCycles
    )]

[JsonSerializable(typeof(ApodEntry))]
[JsonSerializable(typeof(List<ApodEntry>))]

[JsonSerializable(typeof(BingPicture))]
[JsonSerializable(typeof(BingPictures))]

[JsonSerializable(typeof(EarthViewPicture))]
[JsonSerializable(typeof(EarthViewPictureBasic))]
[JsonSerializable(typeof(List<EarthViewPictureBasic>))]

[JsonSerializable(typeof(EpicPicture))]
[JsonSerializable(typeof(List<EpicPicture>))]

[JsonSerializable(typeof(OpenVersePicture))]
[JsonSerializable(typeof(OpenVerseResults))]

[JsonSerializable(typeof(ImageProviderKey))]
[JsonSerializable(typeof(MediaType))]

public partial class AppJsonContext : JsonSerializerContext { }
