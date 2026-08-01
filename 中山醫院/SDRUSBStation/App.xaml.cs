using Serilog;
using System.Configuration;
using System.Data;
using System.Windows;

namespace SDRUSBStation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .Enrich.WithThreadId()
                .Enrich.WithProcessId()
                .WriteTo.Debug() // Output window
                .WriteTo.Console() // Optional
                .WriteTo.File(
                    "logs/app.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    encoding: System.Text.Encoding.UTF8
                )
                .CreateLogger();

            Log.Information("WPF Application started");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("WPF Application exited");
            Log.CloseAndFlush();
            base.OnExit(e);
        }

    }

}
