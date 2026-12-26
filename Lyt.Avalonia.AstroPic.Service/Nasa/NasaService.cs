namespace Lyt.Avalonia.AstroPic.Service.Nasa;

internal class NasaService
{
    // Define the model matching the new WordPress endpoint schema
    public record ApodEntry(
        [property: JsonPropertyName("date")] string Date,
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("media_type")] string MediaType,
        [property: JsonPropertyName("explanation")] string Explanation,
        [property: JsonPropertyName("url")] string ArticleUrl,
        [property: JsonPropertyName("hdurl")] string? HdUrl,
        [property: JsonPropertyName("copyright")] string? Copyright
    );
    
    public static async Task<List<PictureMetadata>> GetPictures()
    {
        // NASA's WordPress endpoint expects a User-Agent header
        using var client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AstroPicApp/2.0");

        // Fetch recent entries (returns a JSON array, newest at index 0)
        // For a specific date, use: "https://nasa.gov"
        const string endpoint = "https://science.nasa.gov/wp-json/wp/v2/apod-basic";
        var entries = await client.GetFromJsonAsync<List<ApodEntry>>(endpoint);
        ApodEntry? today = entries?.FirstOrDefault();
        if (today is null)
        {
            throw new Exception("No Content (null or empty)");
        }

        // Download the image using HdUrl (skip if MediaType is "video")
        if (today.MediaType == "image" && !string.IsNullOrEmpty(today.HdUrl))
        {
            // byte[] imageBytes = await client.GetByteArrayAsync(today.HdUrl);
            List<PictureMetadata> list = [new (today)];
            return list;
        }

        throw new Exception("No Content (null or empty)");
    }
}
