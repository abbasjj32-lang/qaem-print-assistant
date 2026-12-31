using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Qaem.PrintAssistant;

public partial class MainWindow
{
    private bool _updateCheckRunning;

    private async void CheckForUpdates_Click(object sender, RoutedEventArgs e)
    {
        await CheckForUpdatesAsync(automatic: false);
    }

    internal async void CheckUpdatesOnStartup(object? sender, RoutedEventArgs e)
    {
        // Keep startup responsive; the network check begins after the first window paint.
        await Task.Delay(TimeSpan.FromSeconds(3));
        await CheckForUpdatesAsync(automatic: true);
    }

    private async Task CheckForUpdatesAsync(bool automatic)
    {
        if (_updateCheckRunning)
            return;

        _updateCheckRunning = true;
        if (!automatic)
            StatusText.Text = "Checking for updates…";

        try
        {
            var update = await QpaUpdateService.CheckForUpdateAsync();
            if (update is null)
            {
                if (!automatic)
                {
                    StatusText.Text = "QPA is up to date.";
                    MessageBox.Show(this, "You are using the latest stable version of Qaem Print Assistant.",
                        "QPA updates", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                return;
            }

            StatusText.Text = $"QPA {update.Version} is available.";
            var notes = string.IsNullOrWhiteSpace(update.ReleaseNotes)
                ? "No release notes were provided."
                : update.ReleaseNotes.Length > 1800 ? update.ReleaseNotes[..1800] + "…" : update.ReleaseNotes;
            var choice = MessageBox.Show(
                this,
                $"A new stable version ({update.Version}) is available.\n\n{notes}\n\nDownload and install it now? QPA will close during the in-place update. Finish any current work before continuing.",
                "QPA update available",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (choice != MessageBoxResult.Yes)
            {
                StatusText.Text = $"Update {update.Version} is available; installation postponed.";
                return;
            }

            var progress = new Progress<double>(percent =>
            {
                if (IsLoaded)
                    StatusText.Text = $"Downloading and verifying update… {percent:0}%";
            });
            var installerPath = await QpaUpdateService.DownloadAndVerifyInstallerAsync(update, progress);

            StatusText.Text = "Update verified. Starting the in-place installer…";
            var process = Process.Start(new ProcessStartInfo
            {
                FileName = installerPath,
                Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-",
                UseShellExecute = true
            });

            if (process is null)
                throw new InvalidOperationException("Windows could not start the QPA update installer.");

            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            StatusText.Text = automatic ? "Update check unavailable; QPA remains usable offline." : "Update check failed.";
            if (!automatic)
            {
                MessageBox.Show(this,
                    $"QPA could not complete the update check or download.\n\n{ex.Message}\n\nYour current installation has not been changed.",
                    "QPA updates", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        finally
        {
            _updateCheckRunning = false;
        }
    }
}
