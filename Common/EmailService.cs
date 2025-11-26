using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Common
{
    public interface IEmailService
    {
        Task SendMail(string to, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendMail(string to, string subject, string body)
        {
            var smtp = _config.GetSection("Smtp");

            // 檢查是否有必要的設定值
            var host = smtp["Host"];
            var portStr = smtp["Port"];
            var enableSslStr = smtp["EnableSsl"];
            var user = smtp["User"];
            var password = smtp["Password"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(portStr) ||
                string.IsNullOrWhiteSpace(enableSslStr) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(password))
            {
                _logger.LogError("[Common] SMTP 設定不完整 host:{host},port:{port},ssl:{ssl},user:{user},pass:{pass}",host,portStr,enableSslStr,user,password);
                throw new InvalidOperationException("[Common] SMTP 設定不完整");
            }

            if (!int.TryParse(portStr, out var port))
            {
                _logger.LogError("[Common] SMTP Port 格式錯誤：{portStr}", portStr);
                throw new FormatException("[Common] SMTP Port 格式錯誤");
            }

            if (!bool.TryParse(enableSslStr, out var enableSsl))
            {
                _logger.LogError("[Common] SMTP EnableSsl 格式錯誤：{enableSslStr}", enableSslStr);
                throw new FormatException("[Common] SMTP EnableSsl 格式錯誤");
            }
#if DEBUG
            _logger.LogInformation("[Common] 模擬-寄信成功：{to}", to);

            //try
            //{

            //    using var client = new SmtpClient(host, port)
            //    {
            //        EnableSsl = enableSsl,
            //        Credentials = new NetworkCredential(user, password)
            //    };

            //    var mail = new MailMessage(user, to, subject, body);
            //    await client.SendMailAsync(mail);
            //    _logger.LogInformation("[Common]寄信成功：{to}", to);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "[Common]寄信失敗：{Message}", ex.Message);
            //    throw;
            //}
#else

            try
            {

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = enableSsl,
                    Credentials = new NetworkCredential(user, password)
                };

                var mail = new MailMessage(user, to, subject, body);
                await client.SendMailAsync(mail);
                _logger.LogInformation("[Common]寄信成功：{to}", to);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "[Common]寄信失敗：{Message}", ex.Message);
                _logger.LogError("[Common]寄信失敗");
                throw;
            }
#endif
            await Task.CompletedTask;
        }
    }
}