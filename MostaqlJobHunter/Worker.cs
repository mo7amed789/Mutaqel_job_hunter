using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MostaqlJobHunter.Services;

namespace MostaqlJobHunter;

public class Worker : BackgroundService
{
    private readonly MostaqlService _mostaql;
    private readonly DatabaseService _database;
    private readonly TelegramService _telegram;
    private readonly NotificationTelegramService _notificationTelegram;
    private readonly ILogger<Worker> _logger;
    private readonly int _intervalSeconds;
    private readonly HashSet<string> _seenNotifications = new();

    private readonly string[] _keywords =
    {
        // .NET Stack
        ".net", "asp.net", "asp.net core", "c#", "sql server",
        "entity framework", "web api", "clean architecture", "jwt",
        
        // General Programming (Arabic)
        "برمجة", "مبرمج", "مطور", "تطوير", "تطبيق", "تطبيقات", "موقع",
        "مواقع", "برنامج", "واجهة خلفية", "واجهات", "قاعدة بيانات", "قواعد بيانات",
        "خوارزميات", "سكربت",
        
        // General Programming (English)
        "backend", "frontend", "fullstack", "full stack", "api", "database",
        "web", "app", "mobile", "software", "developer", "programmer", "script",
        
        // Other Popular Technologies
        "php", "laravel", "python", "django", "flask", "node", "nodejs",
        "express", "react", "reactjs", "react native", "angular", "vue", "vuejs",
        "javascript", "js", "typescript", "ts", "java", "spring", "flutter",
        "dart", "swift", "ios", "android", "kotlin", "ruby", "golang", "go"
    };

    public Worker(
        MostaqlService mostaql,
        DatabaseService database,
        TelegramService telegram,
        NotificationTelegramService notificationTelegram,
        ILogger<Worker> logger,
        IConfiguration configuration)
    {
        _mostaql = mostaql;
        _database = database;
        _telegram = telegram;
        _notificationTelegram = notificationTelegram;
        _logger = logger;
        _intervalSeconds = configuration.GetValue<int>("Monitor:IntervalSeconds", 10);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker starting. Initializing database schema...");
        try
        {
            await _database.EnsureDatabaseCreatedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize database table. Worker will continue, but database operations may fail.");
        }

        long lastProjectId = 0;
        try
        {
            lastProjectId = await _database.GetLastProjectIdAsync();
            _logger.LogInformation("Last known project ID: {Id}", lastProjectId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch last project ID from database.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Checking for new projects...");
                int newCount = 0;
                long newLastProjectId = lastProjectId;
                bool foundKnown = false;

                for (int page = 1; page <= 2; page++)
                {
                    var projects = await _mostaql.GetProjectsAsync(page);

                    foreach (var project in projects)
                    {
                        if (long.TryParse(project.Id, out var currentId))
                        {
                            if (currentId <= lastProjectId)
                            {
                                foundKnown = true;
                                break;
                            }

                            if (currentId > newLastProjectId)
                                newLastProjectId = currentId;
                        }

                        await _database.SaveAsync(project);

                        await _telegram.SendProjectAsync(project);
                        newCount++;
                    }

                    if (foundKnown)
                    {
                        break; // Stop fetching more pages if we found an old one
                    }
                }

                lastProjectId = newLastProjectId;

                if (newCount == 0)
                {
                    _logger.LogInformation("No new projects");
                }
                else
                {
                    _logger.LogInformation("Found {Count} new projects", newCount);
                }

                // Check Notifications
                _logger.LogInformation("Checking for new notifications...");
                try
                {
                    var notifications = await _mostaql.GetNotificationsAsync();
                    int newNotifCount = 0;

                    foreach (var notif in notifications)
                    {
                        if (!_seenNotifications.Contains(notif.Id))
                        {
                            _seenNotifications.Add(notif.Id);
                            await _notificationTelegram.SendNotificationAsync(notif);
                            newNotifCount++;
                        }
                    }

                    if (newNotifCount > 0)
                    {
                        _logger.LogInformation("Found {Count} new notifications", newNotifCount);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed to fetch notifications (maybe not logged in?): {Message}", ex.Message);
                }

                await Task.Delay(TimeSpan.FromSeconds(_intervalSeconds), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during scraping.");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}