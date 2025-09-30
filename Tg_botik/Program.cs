using System;
using System.Collections.Generic;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

class Program
{
    static Dictionary<long, string> userNames = new Dictionary<long, string>();
    static string token = "8249206403:AAGnehqalQLMmIWubWdFzvIfUZCwswaQw1c";
    static TelegramBotClient bot;

    static void Main()
    {
        Console.WriteLine("Ботик запускается...");
        bot = new TelegramBotClient(token);
        bot.StartReceiving(OnMessage, OnError);

        Console.WriteLine("Бот работает.");
        Console.ReadLine();
    }

    static async Task OnMessage(ITelegramBotClient bot, Update update, CancellationToken token)
    {
        var msg = update.Message;
        if (msg == null) return;

        long chatId = msg.Chat.Id;
        string text = msg.Text ?? "";

        bool userExists = userNames.ContainsKey(chatId);

        if (!userExists)
        {
            if (text == "/start" || string.IsNullOrEmpty(text))
            {
                await bot.SendMessage(chatId, "Привет. Я бот помощи. Скажи мне как тебя зовут и может я помогу тебе с ответом на вопрос");
                return;
            }
            else
            {
                if (text.Length < 2)
                {
                    await bot.SendMessage(chatId, "Имя слишком короткое! Напиши здравое имя:");
                    return;
                }
                if (text.Length > 20)
                {
                    await bot.SendMessage(chatId, "Так не пойдет имя слишком длинное! Сократи до 20 символов:");
                    return;
                }

                userNames[chatId] = text;
                await ShowMainMenu(chatId);
                return;
            }
        }

        string userName = userNames[chatId];

        switch (text)
        {
            case "/start":
            case "Главное меню":
            case "Назад":
                await ShowMainMenu(chatId);
                break;

            case "Частые вопросы":
                await ShowFAQMenu(chatId);
                break;

            case "Примеры команд":
                await ShowExamplesMenu(chatId);
                break;

            case "Какой у нас график работы?":
                await bot.SendMessage(chatId,
                    $"<b>График работы, {userName}:</b>\n\n" +
                    "Понедельник-Пятница: 9:00-18:00\n" +
                    "Суббота: 10:00-16:00\n" +
                    "Воскресенье: выходной",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
                break;

            case "Наши контакты?":
                await bot.SendMessage(chatId,
                    $"<b>Наши контакты, {userName}:</b>\n\n" +
                    "Телефон: 8-800-555-35-35\n" +
                    "Email: krutoiperec.mail.ru\n" +
                    "Адрес: ул. Хинкальная, д. 52",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
                break;

            case "Наши Цены?":
                await bot.SendMessage(chatId,
                    $"<b>Наши цены, {userName}:</b>\n\n" +
                    "• Маленький хинкаль: 100 руб.\n" +
                    "• Стандартный Хинкаль: 200 руб.\n" +
                    "• Премиум мега ХИНКАЛЬ: 350 руб.\n\n" +
                    " <i>Точную стоимость уточняйте у менеджера</i>",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
                break;

            case "Как оформить заказ?":
                await bot.SendMessage(chatId,
                    $"<b>Как оформить заказ, {userName}:</b>\n\n" +
                    "1. Выберите хинкаль\n" +
                    "2. Свяжитесь с нами\n" +
                    "3. Обсудите детали внешнего вида и начинки\n" +
                    "4. Оплатите заказ по карте при получении , либо по QR коду\n" +
                    "5. Получите ваш ХИНКАЛЬ!!!",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
                break;

            case "Как оформить срочный заказ?":
                await bot.SendMessage(chatId,
                    $" <b>Срочный заказ, {userName}:</b>\n\n" +
                    "Для срочных заказов звоните по телефону:\n" +
                    "8-800-555-35-35\n\n" +
                    "Срочные заказы выполняются в течение 20 секунд!!!",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
                break;

            case "Привет":
                await bot.SendMessage(chatId, $"Привет, {userName}!");
                break;

            case "Картинка":
                try
                {
                    await bot.SendPhoto(chatId, "https://avatars.mds.yandex.net/i?id=2aa8e6cb4f17139c26806cd84d22831f13389f9a-10036219-images-thumbs&n=13",
                        caption: $"Вот тебе ХИНКАЛЬ, {userName}");
                }
                catch
                {
                    await bot.SendMessage(chatId, "Не удалось загрузить картинку");
                }
                break;

            case "Видео":
                try
                {
                    await bot.SendVideo(chatId, "https://i.giphy.com/media/v1.Y2lkPTc5MGI3NjExd2V6b3hqZ2J6eG5oY2V1a2N5Z2VqZzBzb2VhZGQ2eGZ6bGZ0dyZlcD12MV9pbnRlcm5hbF9naWZfYnlfaWQmY3Q9Zw/l0Ex3pkpz5p0zWg7m/giphy.mp4",
                       caption: $"Смотри видосик (не получилось с видео ,а гифку блокает), {userName} ");
                }
                catch
                {
                    await bot.SendMessage(chatId, "Не удалось загрузить видео");
                }
                break;

            case "Стикер":
                try
                {
                    await bot.SendSticker(chatId, "CAACAgQAAxkBAAIDuGjVa3MH9vkq2nJvpom2qOZQjyzRAAIEFQACt0xZUJL0CoUiJhqdNgQ");
                    await bot.SendMessage(chatId, $"Вот бибизян, {userName}");
                }
                catch
                {
                    await bot.SendMessage(chatId, "Не удалось отправить стикер");
                }
                break;

            default:
                await bot.SendMessage(chatId,
                    $"Не понимаю тебя, {userName}. Выбери команду из меню ниже:");
                await ShowMainMenu(chatId);
                break;
        }
    }

    static async Task ShowMainMenu(long chatId)
    {
        string userName = userNames[chatId];

        var menu = new ReplyKeyboardMarkup(new[]
        {
            new[] { new KeyboardButton("Частые вопросы") },
            new[] { new KeyboardButton("Примеры команд") }
        })
        { ResizeKeyboard = true };

        await bot.SendMessage(chatId,
            $" <b>Главное меню, {userName}!</b>\n\nВыбери раздел:",
            replyMarkup: menu,
            parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
    }

    static async Task ShowFAQMenu(long chatId)
    {
        string userName = userNames[chatId];

        var faqMenu = new ReplyKeyboardMarkup(new[]
        {
            new[] { new KeyboardButton("Какой у нас график работы?"), new KeyboardButton("Наши контакты?") },
            new[] { new KeyboardButton("Наши Цены?"), new KeyboardButton("Как оформить заказ?") },
            new[] { new KeyboardButton("Как оформить срочный заказ?") },
            new[] { new KeyboardButton("Главное меню") }
        })
        { ResizeKeyboard = true };

        await bot.SendMessage(chatId,
            $" <b>Часто задаваемые вопросы, {userName}:</b>\n\nВыбери вопрос:",
            replyMarkup: faqMenu,
            parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
    }

    static async Task ShowExamplesMenu(long chatId)
    {
        string userName = userNames[chatId];

        var examplesMenu = new ReplyKeyboardMarkup(new[]
        {
            new[] { new KeyboardButton("Привет"), new KeyboardButton("Картинка") },
            new[] { new KeyboardButton("Видео"), new KeyboardButton("Стикер") },
            new[] { new KeyboardButton("Главное меню") }
        })
        { ResizeKeyboard = true };

        await bot.SendMessage(chatId,
            $" <b>Примеры команд, {userName}:</b>\n\nВыбери пример:",
            replyMarkup: examplesMenu,
            parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
    }

    static Task OnError(ITelegramBotClient bot, Exception error, CancellationToken token)
    {
        Console.WriteLine($"Ошибка: {error.Message}");
        return Task.CompletedTask;
    }
}