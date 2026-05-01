using System.Net.Http;
namespace KunToolbox.Services;

public class WebIconService
{
    private static readonly HttpClient Client = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(6)
    };

    public async Task<string> TryGetFaviconAsync(string url)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(url))
                return "";

            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return "";

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
                return "";

            string host = uri.Host;
            if (string.IsNullOrWhiteSpace(host))
                return "";

            string iconDir = System.IO.Path.Combine(AppPaths.IconsDirectory, "Web");
            System.IO.Directory.CreateDirectory(iconDir);

            string safeHost = MakeSafeName(host);
            string target = System.IO.Path.Combine(iconDir, $"{safeHost}.ico");

            // 已缓存则直接使用
            if (System.IO.File.Exists(target))
                return AppPaths.ToRelative(target);

            string faviconUrl = $"{uri.Scheme}://{uri.Host}/favicon.ico";

            using var request = new HttpRequestMessage(HttpMethod.Get, faviconUrl);
            request.Headers.UserAgent.ParseAdd("KunToolbox/1.0");

            using HttpResponseMessage response = await Client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return "";

            byte[] bytes = await response.Content.ReadAsByteArrayAsync();
            if (bytes.Length < 32)
                return "";

            await System.IO.File.WriteAllBytesAsync(target, bytes);
            return AppPaths.ToRelative(target);
        }
        catch
        {
            return "";
        }
    }

    private static string MakeSafeName(string name)
    {
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return string.IsNullOrWhiteSpace(name) ? "web" : name;
    }
}
