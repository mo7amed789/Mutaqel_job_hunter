using AngleSharp;
using AngleSharp.Dom;
using Microsoft.Extensions.Configuration;
using MostaqlJobHunter.Models;

namespace MostaqlJobHunter.Services;

public class MostaqlService
{
    private readonly HttpClient _http;

    public MostaqlService(HttpClient http, Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        _http = http;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            
        var cookie = configuration["Mostaql:SessionCookie"];
        if (!string.IsNullOrEmpty(cookie))
        {
            _http.DefaultRequestHeaders.Add("Cookie", cookie);
        }
    }

    public async Task<List<ProjectModel>> GetProjectsAsync(int page = 1)
    {
        var projects = new List<ProjectModel>();

        var html = await _http.GetStringAsync(
            $"https://mostaql.com/projects?sort=latest&page={page}");

        var context = BrowsingContext.New(Configuration.Default);
        var document = await context.OpenAsync(req => req.Content(html));

        foreach (var card in document.QuerySelectorAll("td.row-td"))
        {
            var link = card.QuerySelector(".card--title a");

            if (link == null)
                continue;

            var url = link.GetAttribute("href") ?? "";
            var id = url.Split('/').Last().Split('-').First();

            DateTime.TryParse(
                card.QuerySelector("time")?.GetAttribute("datetime"),
                out var published);

            projects.Add(new ProjectModel
            {
                Id = id,
                Title = link.TextContent.Trim(),
                Url = url,
                Description = card.QuerySelector(".project__brief")?.TextContent.Trim() ?? "",
                Owner = card.QuerySelector(".project__meta bdi")?.TextContent.Trim() ?? "",
                Published = published
            });
        }

        return projects;
    }

    public async Task<List<MostaqlNotification>> GetNotificationsAsync()
    {
        var notifications = new List<MostaqlNotification>();

        try
        {
            var html = await _http.GetStringAsync("https://mostaql.com/notifications");
            var context = BrowsingContext.New(Configuration.Default);
            var document = await context.OpenAsync(req => req.Content(html));

            // Note: The specific selector may need to be adjusted based on Mostaql's actual HTML structure
            foreach (var item in document.QuerySelectorAll(".notification-item"))
            {
                var link = item.QuerySelector("a");
                if (link == null) continue;

                var url = link.GetAttribute("href") ?? "";
                var id = url.Split('/').LastOrDefault() ?? Guid.NewGuid().ToString();
                
                var contentElem = item.QuerySelector(".notification-content");
                var content = contentElem?.TextContent.Trim() ?? link.TextContent.Trim();

                DateTime.TryParse(
                    item.QuerySelector("time")?.GetAttribute("datetime"),
                    out var date);

                notifications.Add(new MostaqlNotification
                {
                    Id = id,
                    Content = content,
                    Url = url,
                    Date = date
                });
            }
        }
        catch (Exception)
        {
            // If the user isn't logged in, or the structure changed, it might throw or return a redirect.
            // Ignore errors for now, log them in Worker.
            throw;
        }

        return notifications;
    }
}