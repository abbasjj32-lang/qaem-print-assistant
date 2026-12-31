using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

namespace Qaem.PrintAssistant;

internal sealed record QpaUpdateInfo(
    string Version,
    string TagName,
    string ReleaseNotes,
    Uri ReleasePage,
    Uri InstallerUri,
    Uri ChecksumsUri);

internal static class QpaUpdateService
{
    private static readonly Uri LatestReleaseUri =
        new("https://api.github.com/repos/abbasjj32-lang/qaem-print-assistant/releases/latest");

    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All
        })
        {
            Timeout = TimeSpan.FromSeconds(35)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("QaemPrintAssistant-Updater/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public static async Task<QpaUpdateInfo?> CheckForUpdateAsync(CancellationToken cancellationToken = default)
    {
        using var response = await Client.GetAsync(LatestReleaseUri, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var root = document.RootElement;

        if (root.TryGetProperty("draft", out var draft) && draft.GetBoolean())
            return null;
        if (root.TryGetProperty("prerelease", out var prerelease) && prerelease.GetBoolean())
            return null;

        var tag = root.GetProperty("tag_name").GetString();
        if (string.IsNullOrWhiteSpace(tag))
            throw new InvalidDataException("The GitHub release did not include a version tag.");

        var remoteVersion = ParseVersion(tag);
        var currentVersion = Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(0, 0, 0, 0);
        if (remoteVersion <= currentVersion)
            return null;

        var assets = root.GetProperty("assets").EnumerateArray().ToArray();
        var installer = FindAsset(assets, "QPA-Setup-win-x64.exe");
        var checksums = FindAsset(assets, "SHA256SUMS.txt");

        return new QpaUpdateInfo(
            remoteVersion.ToString(3),
            tag,
            root.TryGetProperty("body", out var body) ? body.GetString() ?? string.Empty : string.Empty,
            new Uri(root.GetProperty("html_url").GetString()!),
            installer,
            checksums);
    }

    private static Version ParseVersion(string tag)
    {
        var value = tag.Trim();
        if (value.StartsWith('v') || value.StartsWith('V'))
            value = value[1..];

        var separator = value.IndexOfAny(['-', '+']);
        if (separator >= 0)
            value = value[..separator];

        if (!Version.TryParse(value, out var version))
            throw new InvalidDataException($"Unsupported stable release tag: {tag}");
        return version;
    }

    private static Uri FindAsset(JsonElement[] assets, string requiredName)
    {
        foreach (var asset in assets)
        {
            var name = asset.TryGetProperty("name", out var nameElement) ? nameElement.GetString() : null;
            if (!string.Equals(name, requiredName, StringComparison.OrdinalIgnoreCase))
                continue;

            var url = asset.GetProperty("browser_download_url").GetString();
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
                string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase))
                return uri;

            throw new InvalidDataException($"The release asset URL for {requiredName} is not an approved HTTPS GitHub URL.");
        }

        throw new InvalidDataException($"The release is missing the required asset: {requiredName}");
    }

    public static async Task<string> DownloadAndVerifyInstallerAsync(
        QpaUpdateInfo update,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var checksumsText = await Client.GetStringAsync(update.ChecksumsUri, cancellationToken);
        var installerName = Path.GetFileName(update.InstallerUri.LocalPath);
        var expectedHash = FindExpectedHash(checksumsText, installerName);

        var directory = Path.Combine(Path.GetTempPath(), "QaemPrintAssistant", "Updates");
        Directory.CreateDirectory(directory);
        var installerPath = Path.Combine(directory, $"QPA-Setup-{update.Version}-{Guid.NewGuid():N}.exe");

        try
        {
            using var response = await Client.GetAsync(
                update.InstallerUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? -1;
            await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using (var output = new FileStream(
                installerPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                bufferSize: 81920, useAsync: true))
            {
                var buffer = new byte[81920];
                long received = 0;
                int count;
                while ((count = await input.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken)) > 0)
                {
                    await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                    received += count;
                    if (totalBytes > 0)
                        progress?.Report(Math.Clamp(received * 100d / totalBytes, 0d, 100d));
                }
                await output.FlushAsync(cancellationToken);
            }

            await using var file = File.OpenRead(installerPath);
            var actualHash = Convert.ToHexString(await SHA256.HashDataAsync(file, cancellationToken)).ToLowerInvariant();
            if (!CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.ASCII.GetBytes(actualHash),
                System.Text.Encoding.ASCII.GetBytes(expectedHash)))
                throw new InvalidDataException("The downloaded installer failed its SHA-256 verification.");

            progress?.Report(100d);
            return installerPath;
        }
        catch
        {
            try { if (File.Exists(installerPath)) File.Delete(installerPath); } catch { }
            throw;
        }
    }

    private static string FindExpectedHash(string checksumText, string installerName)
    {
        foreach (var line in checksumText.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var tokens = line.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 2)
                continue;

            var name = tokens[^1].TrimStart('*');
            if (!string.Equals(name, installerName, StringComparison.OrdinalIgnoreCase))
                continue;

            var hash = tokens[0].ToLowerInvariant();
            if (hash.Length == 64 && hash.All(Uri.IsHexDigit))
                return hash;
        }

        throw new InvalidDataException($"The release checksum file does not contain a valid hash for {installerName}.");
    }
}
