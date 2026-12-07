using System.IO;
using System.Text.Json;

namespace SpatialViewer.Models;

public record QgisServerSettings(string WmsUrl, string Layers,
    double CenterLon, double CenterLat, int Zoom);

public record TestSiteSettings(string BaseUrl, string QueryEndpoint);

public record AppSettings(QgisServerSettings QgisServer, TestSiteSettings TestSite)
{
    public static AppSettings Load(string fileName = "appsettings.json")
    {
        var path = Path.Combine(AppContext.BaseDirectory, fileName);
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<AppSettings>(json, options)
               ?? throw new InvalidOperationException($"Could not read {fileName}");
    }
}