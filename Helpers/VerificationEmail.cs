using Fermy_BackEnd.Controllers;
using Fermy_BackEnd.Models.Data;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Fermy_BackEnd.Helpers
{
    public class Email
    {
        private readonly DbEntity _context;
        private readonly IConfiguration _config;
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<AuthController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IStringLocalizer<AuthController> _localizer;
        private readonly GenerateToken _tokenGenerator;

        public Email(
            DbEntity context,
            IOptions<EmailSettings> emailSettings,
            ILogger<AuthController> logger,
             GenerateToken tokenGenerator)
        {
            _context = context;
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _tokenGenerator = tokenGenerator;
        }
        public async Task SendVerificationEmailAsync(User user)
        {
            var token = _tokenGenerator.GenerateRefreshToken();
            var expiry = DateTime.UtcNow.AddHours(24);

            _context.Tokens.Add(new Token
            {
                UserId = user.Id,
                TokenValue = token,
                TokenType = "EmailVerification",
                ExpiryDate = expiry
            });
            await _context.SaveChangesAsync();

            var link = $"https://Fermy_BackEnd-legal-ai.netlify.app/#/verify_email?userId={user.Id}&token={Uri.EscapeDataString(token)}";
            await SendEmailAsync(user.Email, "Verify your Fermy account",
                $"Please verify your email by clicking <a href='{link}'>here</a>. This link expires in 24 hours.");
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            try
            {
                var client = new SendGridClient(_emailSettings.ApiKey);
                var from = new EmailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
                var to = new EmailAddress(toEmail);
                var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlContent);
                var response = await client.SendEmailAsync(msg);

                if (!response.IsSuccessStatusCode)
                    _logger.LogWarning($"Failed to send email to {toEmail}: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email");
            }
        }
    }
}
