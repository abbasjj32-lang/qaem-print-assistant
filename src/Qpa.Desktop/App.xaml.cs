using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows;

namespace Qaem.PrintAssistant;

public partial class App : Application
{
    private const string MutexName = @"Local\QaemPrintAssistant.SingleInstance.v1";
    private const string PipeName = "QaemPrintAssistant.SingleInstance.v1";
    private Mutex? _instanceMutex;
    private CancellationTokenSource? _pipeCancellation;
    private MainWindow? _mainWindow;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _instanceMutex = new Mutex(true, MutexName, out var isPrimary);
        if (!isPrimary)
        {
            var forwarded = await ForwardToPrimaryAsync(e.Args);
            if (!forwarded)
            {
                MessageBox.Show("Qaem Print Assistant is already running, but the open request could not be delivered. Please try again.",
                    "Qaem Print Assistant", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            Shutdown();
            return;
        }

        _pipeCancellation = new CancellationTokenSource();
        _mainWindow = new MainWindow(e.Args);
        _mainWindow.Loaded += _mainWindow.CheckUpdatesOnStartup;
        MainWindow = _mainWindow;
        _mainWindow.Show();

        // Explorer's classic Player verb can start one process per selected file.
        // The first process owns the main window; subsequent processes forward each path here.
        _ = Task.Run(() => ListenForSecondaryLaunchesAsync(_pipeCancellation.Token));
    }

    private async Task ListenForSecondaryLaunchesAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await using var pipe = new NamedPipeServerStream(
                    PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);

                await pipe.WaitForConnectionAsync(cancellationToken);
                using var reader = new StreamReader(pipe, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: false,
                    bufferSize: 1024, leaveOpen: true);
                var line = await reader.ReadLineAsync(cancellationToken);
                var paths = string.IsNullOrWhiteSpace(line)
                    ? Array.Empty<string>()
                    : JsonSerializer.Deserialize<string[]>(line) ?? Array.Empty<string>();

                await Dispatcher.InvokeAsync(() =>
                {
                    if (_mainWindow is null) return;
                    if (paths.Length > 0) _mainWindow.QueueExternalFiles(paths);
                    else _mainWindow.ActivateFromExternalLaunch();
                });
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (IOException)
            {
                if (!cancellationToken.IsCancellationRequested)
                    await Task.Delay(80, cancellationToken).ContinueWith(_ => { }, TaskScheduler.Default);
            }
            catch (ObjectDisposedException)
            {
                break;
            }
        }
    }

    private static async Task<bool> ForwardToPrimaryAsync(string[] arguments)
    {
        var message = JsonSerializer.Serialize(arguments);
        for (var attempt = 0; attempt < 30; attempt++)
        {
            try
            {
                await using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out,
                    PipeOptions.Asynchronous);
                await client.ConnectAsync(400);
                await using var writer = new StreamWriter(client, new UTF8Encoding(false), bufferSize: 1024, leaveOpen: true);
                await writer.WriteLineAsync(message);
                await writer.FlushAsync();
                return true;
            }
            catch (TimeoutException) { }
            catch (IOException) { }
            await Task.Delay(120);
        }
        return false;
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _pipeCancellation?.Cancel();
        _pipeCancellation?.Dispose();
        try { _instanceMutex?.ReleaseMutex(); } catch (ApplicationException) { }
        _instanceMutex?.Dispose();
        base.OnExit(e);
    }
}
