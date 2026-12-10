namespace AssetLog.Api.Services.EmailService
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default);
    }
}