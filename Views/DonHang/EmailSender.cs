using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BaoCaoCuoiKy.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;
        private readonly IConfiguration _configuration;

        public EmailSender(ILogger<EmailSender> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string messageBody)
        {
            var smtpHost     = _configuration["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
            var smtpPort     = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var senderEmail  = _configuration["EmailSettings:SenderEmail"] ?? "";
            var senderPass   = _configuration["EmailSettings:SenderPassword"] ?? "";

            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress("OCOP COFFEE Ẩm Thực", senderEmail));
            mime.To.Add(new MailboxAddress("", toEmail));
            mime.Subject = subject;
            mime.Body = new TextPart("html")
            {
                Text = $@"
<div style='font-family:Arial,sans-serif;max-width:500px;margin:0 auto;border:1px solid #eee;border-radius:10px;overflow:hidden'>
  <div style='background:#d62828;padding:20px;text-align:center'>
    <h2 style='color:#fff;margin:0'>🍽️ OCOP COFFEE Ẩm Thực</h2>
  </div>
  <div style='padding:30px'>
    <p style='font-size:16px;color:#333'>{messageBody}</p>
    <hr style='border:none;border-top:1px solid #eee;margin:20px 0'>
    <p style='font-size:12px;color:#999'>Email này được gửi tự động từ hệ thống OCOP COFFEE.<br>Vui lòng không trả lời email này.</p>
  </div>
</div>"
            };

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(senderEmail, senderPass);
                await client.SendAsync(mime);
                await client.DisconnectAsync(true);
                _logger.LogInformation("Email gửi thành công đến {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi gửi email đến {Email}", toEmail);
                // Fallback: ghi log file để debug
                string logPath = Path.Combine(Directory.GetCurrentDirectory(), "Email_Log.txt");
                File.AppendAllText(logPath,
                    $"[{DateTime.Now}] To: {toEmail} | Subject: {subject} | Body: {messageBody}\n");
            }
        }
    }
}
