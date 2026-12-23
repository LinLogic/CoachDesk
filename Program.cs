using Avalonia;
using System;
using CoachDesk;
using CoachDesk.Data;

namespace CoachDesk;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        DatabaseConnection.Initialize();

        BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    => AppBuilder.Configure<App>()
    .UsePlatformDetect()
    #if DEBUG
    .WithDeveloperTools()
    #endif
    .WithInterFont()
    .LogToTrace();
}