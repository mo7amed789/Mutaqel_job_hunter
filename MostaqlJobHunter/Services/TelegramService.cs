using Microsoft.Extensions.Configuration;
using MostaqlJobHunter.Models;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace MostaqlJobHunter.Services;

public class TelegramService
{
    private readonly TelegramBotClient _bot;
    private readonly long _chatId;

    public TelegramService(IConfiguration configuration)
    {
        var token = configuration["Telegram:BotToken"]!;
        _chatId = long.Parse(configuration["Telegram:ChatId"]!);
        _bot = new TelegramBotClient(token);
    }

    public async Task SendProjectAsync(ProjectModel project)
    {
        var text = $"""
🚀 مشروع جديد في مستقل

📌 العنوان:
{project.Title}

👤 العميل:
{project.Owner}

📝 الوصف:
{project.Description}

🆔 المشروع:
{project.Id}
""";

        var inlineKeyboard = new InlineKeyboardMarkup(
            InlineKeyboardButton.WithUrl("📂 فتح المشروع", project.Url)
        );

        await _bot.SendMessage(
            chatId: _chatId,
            text: text,
            replyMarkup: inlineKeyboard,
            linkPreviewOptions: new Telegram.Bot.Types.LinkPreviewOptions { IsDisabled = true }
        );
    }
}