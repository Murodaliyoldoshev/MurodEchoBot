using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

class Program
{
    private static readonly string Token = "8595258461:AAF87pKGDabPkBxiaNaw_bHCCLHa1e4rb70";

    static async Task Main()
    {
        var bot = new TelegramBotClient(Token);

        try
        {
            var me = await bot.GetMeAsync();
            Console.WriteLine($"Bot ulandi: @{me.Username}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Xato (token yoki internet?): " + ex.Message);
            Console.ReadLine();
            return;
        }

        var options = new ReceiverOptions { ThrowPendingUpdates = true };

        bot.StartReceiving(
            HandleUpdateAsync,
            HandleErrorAsync,
            options
        );

        Console.WriteLine("Bot ishlamoqda... Enter bosib to‘xtat");
        Console.ReadLine();
    }

    static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
    {
        if (update.Message?.Text is string text)
        {
            Console.WriteLine($"Yozildi: {text}");
            await botClient.SendTextMessageAsync(update.Message.Chat.Id, text, cancellationToken: ct);
        }
    }

    static Task HandleErrorAsync(ITelegramBotClient botClient, Exception ex, CancellationToken ct)
    {
        Console.WriteLine($"Xato: {ex.Message}");
        return Task.CompletedTask;
    }
}