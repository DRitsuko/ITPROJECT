using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace ITProjectCostCalculator;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
    }

    private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        LogException(e.Exception, "DispatcherUnhandledException");
        MessageBox.Show($"Необработанная ошибка запуска приложения:\n{e.Exception.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            LogException(ex, "CurrentDomain_UnhandledException");
        }
    }

    private static void LogException(Exception exception, string source)
    {
        try
        {
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_error.log");
            File.AppendAllText(logPath, $"[{DateTime.UtcNow:O}] {source}: {exception}\n\n");
        }
        catch
        {
            // ignore logging failures
        }
    }
}

