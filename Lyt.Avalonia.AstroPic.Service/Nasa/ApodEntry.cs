namespace Lyt.Avalonia.AstroPic.Service.Nasa;

// Define the model matching the new WordPress endpoint schema
public record class ApodEntry(
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("media_type")] string MediaType,
    [property: JsonPropertyName("explanation")] string Explanation,
    [property: JsonPropertyName("url")] string ArticleUrl,
    [property: JsonPropertyName("hdurl")] string? HdUrl,
    [property: JsonPropertyName("copyright")] string? Copyright
);

