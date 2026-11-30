#:property TargetFramework=net11.0-windows
#:property EnableWindowsTargeting=true
#:property PublishAot=false
#:property PublishTrimmed=false
#:property BuiltInComInteropSupport=true
#:project ../src/examples/CrissCross.Avalonia.UI.Gallery/CrissCross.Avalonia.UI.Gallery.csproj

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using CrissCross.Avalonia.UI.Gallery;
using RichTextWindowsAutomation = CrissCross.Avalonia.UI.Controls.RichTextWindowsAutomation;
using Window = Avalonia.Controls.Window;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (!OperatingSystem.IsWindows())
        {
            Console.Error.WriteLine("Native rich text automation requires Windows.");
            return 1;
        }

        return App.CreateDesktopBuilder().StartWithClassicDesktopLifetime(
            args,
            static lifetime => lifetime.Startup += RegisterWindow);
    }

    private static void RegisterWindow(object? sender, ControlledApplicationLifetimeStartupEventArgs args)
    {
        if (sender is not IClassicDesktopStyleApplicationLifetime { MainWindow: Window window })
        {
            throw new InvalidOperationException("The gallery did not create its main window.");
        }

        IDisposable? registration = null;
        window.Opened += (_, _) => registration = RichTextWindowsAutomation.Enable(window);
        window.Closed += (_, _) => registration?.Dispose();
    }
}
