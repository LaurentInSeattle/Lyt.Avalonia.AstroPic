using System.Globalization;
using System.Text.RegularExpressions;

using static Lyt.Avalonia.AstroPic.Service.Nasa.NasaService;

namespace Lyt.Avalonia.AstroPic.Service;

public class PictureMetadata
{
    private static readonly List<string> SupportedPicturesFileExtensions =
    [
        "jpg",
        "jpeg",
        "JPG",
        "JPEG",
        "png",
        "PNG"
    ];

    public PictureMetadata()
    {
        this.Provider = ImageProviderKey.Unknown;
        this.Date = DateTime.Now.Date;
        this.MediaType = MediaType.Image;
    }

    internal PictureMetadata(EarthViewPicture earthViewPicture)
    {
        this.Provider = ImageProviderKey.EarthView;
        this.Date = DateTime.Now.Date;
        this.MediaType = MediaType.Image;
        this.Url = earthViewPicture.PhotoUrl;
        this.Title = earthViewPicture.Title;
        this.Title = this.Title.Replace("\u2013 Earth View from Google", string.Empty);
        this.Description = string.Empty;
        this.Copyright = earthViewPicture.Copyright;
    }

    internal PictureMetadata(BingPicture bingPicture)
    {
        this.Provider = ImageProviderKey.Bing;
        this.Date = DateTime.Now.Date;
        this.MediaType = MediaType.Image;
        this.Url = string.Concat(BingService.Endpoint, bingPicture.PartialUrl);

        string? copyright = bingPicture.Copyright;
        this.Title = copyright;
        this.Copyright = copyright;
        this.Description = bingPicture.Title;

        if (!string.IsNullOrWhiteSpace(copyright))
        {
            string[] tokens =
                copyright.Split(['(', ')'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tokens.Length == 2)
            {
                this.Title = tokens[0];
                this.Copyright = tokens[1];
            }
        }
    }

    internal PictureMetadata(ApodEntry apodEntry)
    {
        // Helper to strip HTML tags and decode entities from text fields
        static string CleanHtml(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            } 

            string noTags = Regex.Replace(input, "<.*?>", " ");
            string decoded = WebUtility.HtmlDecode(noTags);
            return Regex.Replace(decoded, @"\s+", " ").Trim();
        }

        this.Provider = ImageProviderKey.Nasa;
        this.Date = DateTime.Parse(apodEntry.Date);
        this.MediaType = apodEntry.MediaType == "image" ? MediaType.Image : MediaType.Video;
        this.Url = apodEntry.HdUrl;
        this.Title = CleanHtml(apodEntry.Title);
        this.Description = CleanHtml(apodEntry.Explanation);
        this.Copyright = CleanHtml(apodEntry.Copyright);
    }

    internal PictureMetadata(OpenVersePicture openVersePicture)
    {
        this.Provider = ImageProviderKey.OpenVerse;
        this.Date = DateTime.Parse(openVersePicture.Date);
        this.MediaType = MediaType.Image ;
        this.Url = openVersePicture.Url;
        this.Title = openVersePicture.Title;
        this.Copyright = string.Format("Copyright / Author: {0}" ,  openVersePicture.Creator);
        this.Description = openVersePicture.Attribution; 

        // Override date, so that it is one of today's picture 
        this.Date = DateTime.Now.Date;
    }

    internal PictureMetadata(EpicPicture epicPicture)
    {
        // Example URL 
        //  https://api.nasa.gov/EPIC/archive/natural/2019/05/30/png/epic_1b_20190530011359.png?api_key=DEMO_KEY
        const string urlFormat =
            "https://api.nasa.gov/EPIC/archive/natural/{0:D4}/{1:D2}/{2:D2}/png/{3}.png?api_key=DEMO_KEY";
        try
        {
            // Can be bad ? 
            string? photoPartialUrl = epicPicture.PhotoPartialUrl; 

            // Date as: year, month, day followed by time: "2025-04-17 00:03:42"
            // This is the date of the day when the picture was taken
            // We use it for URL and title 
            string date = epicPicture.Date[..10];
            string[] tokens = date.Split(['-'], StringSplitOptions.RemoveEmptyEntries);
            if ((tokens.Length == 3) && (!string.IsNullOrWhiteSpace(photoPartialUrl)))
            {
                int year = int.Parse(tokens[0]);
                int month = int.Parse(tokens[1]);
                int day = int.Parse(tokens[2]);
                this.Date = new DateTime(year, month, day);
                this.Url = string.Format(urlFormat, year, month, day, epicPicture.PhotoPartialUrl);
                this.Title = this.Date.ToLongDateString();

                // Override date, so that it is one of today's picture 
                this.Date = DateTime.Now.Date;
            }
            else
            {
                this.Title = epicPicture.Title;
                throw new Exception("Bad date or bad url");
            } 
        } 
        catch (Exception ex) 
        {
            Debug.WriteLine(ex);
            this.Date = DateTime.Parse("05/12/1958", new CultureInfo ("en-US"));
            this.Url = string.Empty;
        }

        this.Provider = ImageProviderKey.Epic;
        this.MediaType = MediaType.Image ;
        this.Description = string.Empty;
        this.Copyright = epicPicture.Copyright;
    }

    public string? UrlFileExtension()
    {
        if ((this.MediaType != MediaType.Image) || string.IsNullOrWhiteSpace(this.Url))
        {
            return string.Empty;
        }

        string[] tokens = this.Url.Split(['.'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string maybeExtension = tokens[^1];
        if (SupportedPicturesFileExtensions.Contains(maybeExtension) ) 
        {
            return maybeExtension;
        }

        foreach (string extension in SupportedPicturesFileExtensions)
        {
            if (maybeExtension.Contains(extension, StringComparison.InvariantCultureIgnoreCase))
            {
                return extension;
            }
        }

        return "jpg"; 
    }

    public string TodayImageFilePath()
    {
        string? maybeExtension = this.UrlFileExtension();
        string extension = string.IsNullOrWhiteSpace(maybeExtension) ? "jpg" : maybeExtension;
        return string.Format("{0}_Today.{1}", this.Provider.ToString(), extension);
    }

    [JsonRequired]
    public ImageProviderKey Provider { get; set; }

    [JsonRequired]
    public DateTime Date { get; set; }

    [JsonRequired]
    public MediaType MediaType { get; set; }

    [JsonRequired]
    public string? Url { get; set; } = string.Empty;

    [JsonRequired]
    public string? Title { get; set; } = string.Empty;

    [JsonRequired]
    public string? Description { get; set; } = string.Empty;

    [JsonRequired]
    public string? Copyright { get; set; } = string.Empty;

    public string? TranslationLanguage { get; set; } = string.Empty;

    public string? TranslatedTitle { get; set; } = string.Empty;

    public string? TranslatedDescription { get; set; } = string.Empty;

}
