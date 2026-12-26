namespace Lyt.Avalonia.AstroPic.Model;

[JsonSourceGenerationOptions(
    WriteIndented = true,
    AllowTrailingCommas = true,
    IgnoreReadOnlyProperties = true,
    IgnoreReadOnlyFields = true,
    ReferenceHandler = JsonKnownReferenceHandler.IgnoreCycles
    )]

[JsonSerializable(typeof(AstroPicModel))]

[JsonSerializable(typeof(Picture))]
[JsonSerializable(typeof(PictureMetadata))]
[JsonSerializable(typeof(Provider))]

[JsonSerializable(typeof(ImageProviderKey))]
[JsonSerializable(typeof(MediaType))]

public partial class AppJsonContext : JsonSerializerContext { }
