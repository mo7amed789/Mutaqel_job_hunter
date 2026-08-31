using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MostaqlJobHunter.Services;
using System.IO;
using System.Text;
using Serilog;

namespace MostaqlJobHunter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;
            var builder = Host.CreateApplicationBuilder(args);
            
            // Configure Serilog with base directory for Windows Service support
            var logPath = Path.Combine(AppContext.BaseDirectory, "logs", "log-.txt");
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
                .WriteTo.Console()
                .WriteTo.File(logPath, rollingInterval: RollingInterval.Day,
                              outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            builder.Services.AddSerilog();
            builder.Services.AddWindowsService(options =>
            {
                options.ServiceName = "MostaqlJobHunter";
            });

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddHostedService<Worker>();
            builder.Services.AddHttpClient<MostaqlService>();
            builder.Services.AddSingleton<TelegramService>();
            builder.Services.AddSingleton<NotificationTelegramService>();

            var host = builder.Build();
            host.Run();
        }
    }
}