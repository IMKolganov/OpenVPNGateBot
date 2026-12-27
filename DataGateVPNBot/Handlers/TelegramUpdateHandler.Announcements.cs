using DataGateVPNBot.Services.DashboardServices;
using DataGateVPNBot.Services.DashboardServices.Interfaces;
using DataGateMonitor.SharedModels.DataGateMonitor.Announcements.Requests;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DataGateVPNBot.Handlers;

public partial class TelegramUpdateHandler
{
    private const string AnnounceUsage =
        "Usage: put the title on the first line and the text below it.\n\n" +
        "/announce Maintenance tonight\n" +
        "Servers restart at 23:00 UTC.\n\n" +
        "Everyone sees it in the apps. Withdraw with /announce_delete <id>.";

    /// <summary>First line is the title, the remaining lines are the text. Public for unit tests.</summary>
    public static CreateAnnouncementRequest? ParseAnnouncement(string? argument)
    {
        var parts = argument?.Trim().Split('\n', 2);
        if (parts is not { Length: 2 })
            return null;

        var title = parts[0].Trim();
        var message = parts[1].Trim();

        return title.Length == 0 || message.Length == 0
            ? null
            : new CreateAnnouncementRequest { Title = title, Message = message };
    }

    private async Task<Message?> AdminAnnounceAsync(Message msg, string? argument,
        CancellationToken cancellationToken)
    {
        // Editing the command message must not publish a second copy.
        if (msg.EditDate is not null)
            return null;

        return await RunAnnouncementCommandAsync(msg, async service =>
        {
            var request = ParseAnnouncement(argument);
            if (request is null)
                return AnnounceUsage;

            var created = await service.CreateAsync(request, cancellationToken);
            return $"✅ Announcement #{created.Id} published.\n" +
                   $"Withdraw: {BotCommands.CommandAnnounceDelete} {created.Id}";
        }, cancellationToken);
    }

    private async Task<Message?> AdminDeleteAnnouncementAsync(Message msg, string? argument,
        CancellationToken cancellationToken)
    {
        if (msg.EditDate is not null)
            return null;

        return await RunAnnouncementCommandAsync(msg, async service =>
        {
            if (!int.TryParse(argument?.Trim(), out var id) || id <= 0)
                return $"Usage: {BotCommands.CommandAnnounceDelete} <id>";

            return await service.DeleteAsync(id, cancellationToken)
                ? $"✅ Announcement #{id} withdrawn."
                : $"❌ Announcement #{id} was not deleted. Check the id.";
        }, cancellationToken);
    }

    private async Task<Message> RunAnnouncementCommandAsync(Message msg,
        Func<AnnouncementsDashboardService, Task<string>> action, CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var tgUserService = scope.ServiceProvider.GetRequiredService<ITelegramBotUserService>();

        string reply;
        if (!await tgUserService.IsTelegramDashboardAdminAsync(msg.From!.Id, cancellationToken))
        {
            reply = "⛔ This command is only for bot administrators.";
        }
        else
        {
            try
            {
                reply = await action(scope.ServiceProvider.GetRequiredService<AnnouncementsDashboardService>());
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Admin announcement command failed");
                reply = $"❌ {ex.Message}";
                if (reply.Length > 500)
                    reply = reply[..500] + "…";
            }
        }

        return await _botClient.SendMessage(msg.Chat.Id, reply, cancellationToken: cancellationToken);
    }
}
