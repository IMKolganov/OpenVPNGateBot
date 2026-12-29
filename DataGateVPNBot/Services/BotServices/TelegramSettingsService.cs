using DataGateVPNBot.Handlers;
using DataGateVPNBot.Models;
using DataGateVPNBot.Models.Configurations;
using DataGateVPNBot.Services.BotServices.Interfaces;
using DataGateMonitor.SharedModels.Enums;
using Microsoft.Extensions.Options;
using Telegram.Bot.Types;

namespace DataGateVPNBot.Services.BotServices;

public class TelegramSettingsService(
    IOptions<TelegramStarsConfiguration> starsOptions,
    IOptions<CryptoPayConfiguration> cryptoPayOptions) : ITelegramSettingsService
{
    private static readonly LocalizedBotCommand[] UserCommands =
    [
        new()
        {
            Command = BotCommands.CommandGetMyFiles,
            Descriptions = new()
            {
                ["en"] = "Get your files for connecting to the VPN",
                ["ru"] = "Получите свои файлы для подключения к VPN",
                ["el"] = "Αποκτήστε τα αρχεία σας για σύνδεση στο VPN"
            }
        },
        new()
        {
            Command = BotCommands.CommandMakeNewFile,
            Descriptions = new()
            {
                ["en"] = "Create a new file for connecting to the VPN",
                ["ru"] = "Создайте новый файл для подключения к VPN",
                ["el"] = "Δημιουργήστε ένα νέο αρχείο για σύνδεση στο VPN"
            }
        },
        new()
        {
            Command = BotCommands.CommandDeleteSelectedFile,
            Descriptions = new()
            {
                ["en"] = "Delete a specific file",
                ["ru"] = "Удалить выбранный файл",
                ["el"] = "Διαγραφή συγκεκριμένου αρχείου"
            }
        },
        new()
        {
            Command = BotCommands.CommandDeleteAllFiles,
            Descriptions = new()
            {
                ["en"] = "Delete all files",
                ["ru"] = "Удалить все файлы",
                ["el"] = "Διαγραφή όλων των αρχείων"
            }
        },
        new()
        {
            Command = BotCommands.CommandHowToUse,
            Descriptions = new()
            {
                ["en"] = "Instructions on how to use the VPN",
                ["ru"] = "Инструкция по использованию VPN",
                ["el"] = "Οδηγίες χρήσης VPN"
            }
        },
        new()
        {
            Command = BotCommands.CommandInstallClient,
            Descriptions = new()
            {
                ["en"] = "Get a link to download OpenVPN client",
                ["ru"] = "Ссылка на загрузку клиента OpenVPN",
                ["el"] = "Λήψη του OpenVPN client"
            }
        },
        new()
        {
            Command = BotCommands.CommandAboutBot,
            Descriptions = new()
            {
                ["en"] = "Information about the bot",
                ["ru"] = "Информация о боте",
                ["el"] = "Πληροφορίες για το bot"
            }
        },
        new()
        {
            Command = BotCommands.CommandAboutProject,
            Descriptions = new()
            {
                ["en"] = "Information about the project",
                ["ru"] = "Информация о проекте",
                ["el"] = "Πληροφορίες για το έργο"
            }
        },
        new()
        {
            Command = BotCommands.CommandContacts,
            Descriptions = new()
            {
                ["en"] = "Developer contacts",
                ["ru"] = "Контакты разработчика",
                ["el"] = "Στοιχεία επικοινωνίας του προγραμματιστή"
            }
        },
        new()
        {
            Command = BotCommands.CommandDonate,
            Descriptions = new()
            {
                ["en"] = "Support with Telegram Stars",
                ["ru"] = "Поддержать Telegram Stars",
                ["el"] = "Υποστήριξη με Telegram Stars"
            }
        },
        new()
        {
            Command = BotCommands.CommandChangeLanguage,
            Descriptions = new()
            {
                ["en"] = "Change your language",
                ["ru"] = "Изменить язык",
                ["el"] = "Αλλάξτε τη γλώσσα σας"
            }
        },
        new()
        {
            Command = BotCommands.CommandLinkAccount,
            Descriptions = new()
            {
                ["en"] = "Link your app account using a code from the client",
                ["ru"] = "Привязать аккаунт приложения кодом из клиента",
                ["el"] = "Σύνδεση λογαριασμού εφαρμογής με κωδικό από τον client"
            }
        },
    ];

    private static readonly LocalizedBotCommand[] AdminCommands =
    [
        new()
        {
            Command = BotCommands.CommandAnnounce,
            Descriptions = new()
            {
                ["en"] = "Admin: publish an announcement to the apps",
                ["ru"] = "Админ: выпустить уведомление в приложениях",
                ["el"] = "Διαχειριστής: δημοσίευση ανακοίνωσης στις εφαρμογές"
            }
        },
        new()
        {
            Command = BotCommands.CommandAnnounceDelete,
            Descriptions = new()
            {
                ["en"] = "Admin: withdraw — /announce_delete <id>",
                ["ru"] = "Админ: отозвать — /announce_delete <id>",
                ["el"] = "Διαχειριστής: απόσυρση — /announce_delete <id>"
            }
        },
        new()
        {
            Command = BotCommands.CommandRefreshProfilePhotos,
            Descriptions = new()
            {
                ["en"] = "Admin: sync all user profile photos to the dashboard",
                ["ru"] = "Админ: обновить аватарки всех пользователей в панели",
                ["el"] = "Διαχειριστής: συγχρονισμός φωτογραφιών προφίλ όλων των χρηστών"
            }
        },
        new()
        {
            Command = BotCommands.CommandUnsubscribedVpnUsers,
            Descriptions = new()
            {
                ["en"] = "Admin: list Free/Default VPN users without channel subscription",
                ["ru"] = "Админ: список Free/Default VPN без подписки на канал",
                ["el"] = "Διαχειριστής: λίστα Free/Default VPN χωρίς συνδρομή καναλιού"
            }
        },
        new()
        {
            Command = BotCommands.CommandRemindChannelSubscribe,
            Descriptions = new()
            {
                ["en"] = "Admin: TG DM remind — /remind_channel_subscribe <userId|tgId>",
                ["ru"] = "Админ: TG-напоминание — /remind_channel_subscribe <userId|tgId>",
                ["el"] = "Διαχειριστής: υπενθύμιση TG — /remind_channel_subscribe <userId|tgId>"
            }
        },
        new()
        {
            Command = BotCommands.CommandRemindChannelEmail,
            Descriptions = new()
            {
                ["en"] = "Admin: email link+channel — /remind_channel_email <userId>",
                ["ru"] = "Админ: email связка+канал — /remind_channel_email <userId>",
                ["el"] = "Διαχειριστής: email σύνδεση+κανάλι — /remind_channel_email <userId>"
            }
        }
    ];

    public BotCommand[] GetTelegramMenuByLanguage(Language language, bool includeAdminCommands = false)
    {
        var langCode = language switch
        {
            Language.English => "en",
            Language.Russian => "ru",
            Language.Greek => "el",
            _ => throw new ArgumentOutOfRangeException(nameof(language), language, null)
        };

        IEnumerable<LocalizedBotCommand> source = UserCommands;
        if (!DonationFeatureFlags.IsAnyDonationChannelLive(starsOptions.Value, cryptoPayOptions.Value))
            source = source.Where(c => c.Command != BotCommands.CommandDonate);

        if (includeAdminCommands)
            source = source.Concat(AdminCommands);

        return source.Select(c => c.ToTelegramCommand(langCode)).ToArray();
    }
}
