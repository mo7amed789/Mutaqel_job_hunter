using Microsoft.Extensions.Configuration;
using MostaqlJobHunter.Models;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace MostaqlJobHunter.Services;

public class NotificationTelegramService
{
    private readonly TelegramBotClient _bot;
    private readonly long _chatId;

    public NotificationTelegramService(IConfiguration configuration)
    {
        var token = configuration["TelegramNotifications:BotToken"]!;
        _chatId = long.Parse(configuration["TelegramNotifications:ChatId"]!);
        _bot = new TelegramBotClient(token);
    }

    public async Task SendNotificationAsync(MostaqlNotification notification)
    {
        var text = $"""
🔔 تنبيه جديد من مستقل

📝 التفاصيل:
{notification.Content}

⏰ التاريخ:
{notification.Date:g}
""";

        var inlineKeyboard = new InlineKeyboardMarkup(
            InlineKeyboardButton.WithUrl("📂 فتح التنبيه", notification.Url)
        );

        await _bot.SendMessage(
            chatId: _chatId,
            text: text,
            replyMarkup: inlineKeyboard,
            linkPreviewOptions: new Telegram.Bot.Types.LinkPreviewOptions { IsDisabled = true }
        );
    }
}
