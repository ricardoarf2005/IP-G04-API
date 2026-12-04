using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace AssetLog.Api.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                throw new ArgumentException("Recipient email cannot be empty.", nameof(toEmail));
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                throw new ArgumentException("Email subject cannot be empty.", nameof(subject));
            }

            try
            {
                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var portValue = _configuration["EmailSettings:Port"];
                var fromEmail = _configuration["EmailSettings:Username"];
                var password = _configuration["EmailSettings:Password"];

                if (string.IsNullOrWhiteSpace(smtpServer) ||
                    !int.TryParse(portValue, out var port) ||
                    string.IsNullOrWhiteSpace(fromEmail) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    throw new InvalidOperationException("Email SMTP settings are missing or invalid.");
                }

                var email = new MimeMessage();
                email.From.Add(new MailboxAddress("AssetLog", fromEmail));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;
                email.Body = new TextPart("html") { Text = body };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls, cancellationToken);
                await smtp.AuthenticateAsync(fromEmail, password, cancellationToken);
                await smtp.SendAsync(email, cancellationToken);
                await smtp.DisconnectAsync(true, cancellationToken);

                return true;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Could not send email to {Recipient}", toEmail);
                return false;
            }
        }
    }
}