
namespace Lyt.Avalonia.AstroPic.Service;

using System.Text.Json.Serialization.Metadata;

public static class SerializationUtilities
{
    public const string ResourcesExtension = ".json";

    private const string ResourcesPath = "Lyt.Avalonia.AstroPic.Resources.";

    private static readonly Assembly serviceAssembly;
    private static string[]? serviceResourceNames;

    static SerializationUtilities()
    {
        serviceAssembly = Assembly.GetExecutingAssembly();
    }

    public static string? GetFullResourceName(string name)
    {
        serviceResourceNames ??= serviceAssembly.GetManifestResourceNames();
        return serviceResourceNames.Single(str => str.EndsWith(name));
    }

    public static string LoadEmbeddedTextResource(string name, out string? resourceName)
    {
        resourceName = SerializationUtilities.GetFullResourceName(name);
        if (!string.IsNullOrEmpty(resourceName))
        {
            var stream = serviceAssembly.GetManifestResourceStream(resourceName);
            if (stream is not null)
            {
                using (stream)
                using (var reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        throw new Exception("Failed to load resource: " + name);
    }

    public static byte[] LoadEmbeddedBinaryResource(string name, out string? resourceName)
    {
        resourceName = SerializationUtilities.GetFullResourceName(name);
        if (!string.IsNullOrEmpty(resourceName))
        {
            var stream = serviceAssembly.GetManifestResourceStream(resourceName);
            if (stream is not null)
            {
                using (stream)
                {
                    byte[] bytes = new byte[stream.Length];
                    int bytesRead = stream.Read(bytes, 0, bytes.Length);
                    if (bytesRead !=  bytes.Length)
                    {
                        throw new Exception("Failed to read resource stream: " + name);
                    }

                    return bytes; 
                }
            }
        }

        throw new Exception("Failed to load resource: " + name);
    }

    public static string Serialize<T>(T deserialized, JsonTypeInfo<T> jsonTypeInfo) where T : class
    {
        try
        {
            string serialized = JsonSerializer.Serialize(deserialized, jsonTypeInfo);
            if (!string.IsNullOrWhiteSpace(serialized))
            {
                return serialized;
            }

            throw new Exception();
        }
        catch (Exception ex)
        {
            string msg = "Failed to serialize " + typeof(T).FullName + "\n" + ex.ToString();
            throw new Exception(msg, ex);
        }
    }

    public static T Deserialize<T>(string serialized, JsonTypeInfo<T> jsonTypeInfo) where T : class
    {
        try
        {
            object? deserialized = JsonSerializer.Deserialize(serialized, jsonTypeInfo);
            if (deserialized is T deserializedOfT)
            {
                return deserializedOfT;
            }

            throw new Exception();
        }
        catch (Exception ex)
        {
            string msg = "Failed to deserialize " + typeof(T).FullName + "\n" + ex.ToString();
            throw new Exception(msg, ex);
        }
    }

    internal static List<EarthViewPictureBasic>? LoadEarthViewPhotoLibrary(out string message)
    {
        string name = "EarthViewPhotos";
        try
        {
            message = string.Empty;
            string resourceFileName = name + ResourcesExtension;
            string serialized =
                SerializationUtilities.LoadEmbeddedTextResource(resourceFileName, out string? resourceFullName);
            var jsonTypeInfo = AppJsonContext.Default.ListEarthViewPictureBasic;
            var earthViewPhotoLibrary = SerializationUtilities.Deserialize<List<EarthViewPictureBasic>>(serialized, jsonTypeInfo);
            return earthViewPhotoLibrary;
        }
        catch (Exception ex)
        {
            message = "Failed to load " + name + ": \n" + ex.ToString();
            return null;
        }
    }
}
