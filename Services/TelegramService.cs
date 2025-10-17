using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Threading.Tasks;

namespace CandidateSelection.Services
{
    public class TelegramService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public TelegramService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task SendMessageAsync(string message)
        {
            var botToken = _configuration["Telegram:BotToken"];
            var chatId = _configuration["Telegram:ChatId"];

            if (string.IsNullOrEmpty(botToken) || string.IsNullOrEmpty(chatId))
            {
                // Don't fail, just log that the bot is not configured
                System.Console.WriteLine("Telegram bot is not configured. Message was: " + message);
                return;
            }
            
            var encodedMessage = System.Web.HttpUtility.UrlEncode(message);
            var url = $"https://api.telegram.org/bot{botToken}/sendMessage?chat_id={chatId}&text={encodedMessage}&parse_mode=Markdown";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Console.WriteLine($"Error sending Telegram message. Status: {response.StatusCode}, Response: {errorContent}");
            }
        }
    }
}
