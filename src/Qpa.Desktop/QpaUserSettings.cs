using System.IO;
using System.Text;
using System.Text.Json;

namespace Qaem.PrintAssistant;

/// <summary>
/// Small per-user preferences store. It contains UI choices only, never documents or images.
/// </summary>
internal sealed class QpaUserSettings
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "QaemSystem",
        "Qaem Print Assistant",
        "settings.json");

    public bool UseWindowsPrintDialog { get; set; }

    public bool CloseAfterPrint { get; set; } = true;

    public static QpaUserSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new QpaUserSettings();

            return JsonSerializer.Deserialize<QpaUserSettings>(File.ReadAllText(SettingsPath))
                ?? new QpaUserSettings();
        }
        catch
        {
            // A missing or malformed preference file must never prevent QPA from starting.
            return new QpaUserSettings();
        }
    }

    public bool TrySave(out string? error)
    {
        error = null;
        string? temporaryPath = null;

        try
        {
            var directory = Path.GetDirectoryName(SettingsPath)!;
            Directory.CreateDirectory(directory);
            temporaryPath = SettingsPath + ".tmp";

            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(temporaryPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(temporaryPath, SettingsPath, overwrite: true);
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            try
            {
                if (temporaryPath is not null && File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
            catch { /* Keep the original save error. */ }
            return false;
        }
    }
}
