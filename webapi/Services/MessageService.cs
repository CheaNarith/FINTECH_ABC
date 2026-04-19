using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
namespace FINTECH_PROJECT.Services
{
    public class MessageService
    {
        private readonly IConfiguration configuration;
        private readonly IHttpClientFactory httpClientFactory;

        public MessageService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            this.configuration = configuration;
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<bool> ToEmail(string address, string subject, string message)
        {
            var smtpHost = GetSetting("Message:Smtp:Host", "SmtpHost");
            var smtpUser = GetSetting("Message:Smtp:User", "SmtpUser");
            var smtpPass = GetSetting("Message:Smtp:Password", "SmtpPassword");
            var smtpSender = GetSetting("Message:Smtp:Sender", "SmtpSender");
            var smtpPort = GetIntSetting("Message:Smtp:Port", "SmtpPort");

            if (string.IsNullOrEmpty(smtpHost) ||
                !smtpPort.HasValue ||
                string.IsNullOrEmpty(smtpUser) ||
                string.IsNullOrEmpty(smtpPass) ||
                string.IsNullOrEmpty(smtpSender))
                return false;

            var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress(smtpSender, smtpUser));
            mail.To.Add(new MailboxAddress(address, address));
            mail.Subject = subject;
            mail.Body = new TextPart("html") { Text = message };

            try
            {
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(smtpHost, smtpPort.Value, MailKit.Security.SecureSocketOptions.SslOnConnect);
                await smtp.AuthenticateAsync(smtpUser, smtpPass);
                await smtp.SendAsync(mail);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> ToTelegram(string chatId, string message)
        {
            var tgBotToken = GetSetting("Message:Telegram:BotToken", "TelegramBotToken");

            if (string.IsNullOrEmpty(tgBotToken)) return false;

            var data = new Dictionary<string, string>
            {
                { "chat_id", chatId },
                { "text", message },
                { "parse_mode", "markdown" }
            };

            var client = httpClientFactory.CreateClient();
            var content = new FormUrlEncodedContent(data);
            var response = await client.PostAsync($"https://api.telegram.org/bot{tgBotToken}/sendMessage", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ToSMS(string phone, string message)
        {
            return await ToSMS(phone, message, null, null, null, null, null, null);
        }

        public async Task<bool> ToSMS(
            string phone,
            string message,
            string? apiEndpoint,
            string? username,
            string? password,
            string? sender,
            string? intl,
            string? cd)
        {
            var smsServer = apiEndpoint ?? GetSetting("Message:Sms:ApiEndpoint", "SmsApiEndpoint");
            var smsUser = username ?? GetSetting("Message:Sms:Username", "SmsUsername");
            var smsPass = password ?? GetSetting("Message:Sms:Password", "SmsPassword");
            var smsSender = sender ?? GetSetting("Message:Sms:Sender", "SmsSender");
            var smsIntl = intl ?? GetSetting("Message:Sms:Int", "SmsIntl") ?? "0";
            var smsCd = cd ?? GetSetting("Message:Sms:Cd", "SmsCd") ?? string.Empty;

            if (string.IsNullOrEmpty(smsServer) ||
                string.IsNullOrEmpty(smsUser) ||
                string.IsNullOrEmpty(smsPass) ||
                string.IsNullOrEmpty(smsSender))
                return false;

            var data = new Dictionary<string, string>
            {
                { "username", smsUser },
                { "pass", smsPass },
                { "sender", smsSender },
                { "smstext", message },
                { "gsm", phone },
                { "int", smsIntl },
                { "cd", smsCd }
            };

            try
            {
                var client = httpClientFactory.CreateClient();
                var content = new FormUrlEncodedContent(data);
                var response = await client.PostAsync(smsServer, content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private string? GetSetting(params string[] keys)
        {
            foreach (var key in keys)
            {
                var value = configuration[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return null;
        }

        private int? GetIntSetting(params string[] keys)
        {
            var value = GetSetting(keys);
            return int.TryParse(value, out var parsed) ? parsed : null;
        }
    }
}
