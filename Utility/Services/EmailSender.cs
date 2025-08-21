
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using MimeKit;
using Utility.Helpers;
using Utility.Services.IService;

namespace Utility.Services
{
    public class EmailSender: IEmailSender
    {
        private readonly EmailConfiguration _emailConfig;
        private readonly ILogger<EmailSender>? _logger;
        public EmailSender(EmailConfiguration emailConfig, ILogger<EmailSender>? logger = null)
        {
            _emailConfig = emailConfig;
            _logger = logger;
        }

        public async Task SendEmailAsync(Message message)
        {
            var emailMessage = CreateEmailMessage(message);
            await SendAsync(emailMessage);
        }

        private MimeMessage CreateEmailMessage(Message message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(_emailConfig.From, _emailConfig.Username));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = message.Subject;
            emailMessage.Body = new TextPart("html")
            {
                Text = message.Content
            };
            return emailMessage;
        }

        private async Task SendAsync(MimeMessage emailMessage)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    _logger?.LogInformation("Connecting to SMTP server");
                    await client.ConnectAsync(_emailConfig.smtpServer, _emailConfig.Port, MailKit.Security.SecureSocketOptions.StartTls);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    _logger?.LogInformation("Authenticating");
                    await client.AuthenticateAsync(_emailConfig.Username, _emailConfig.Password);
                    _logger?.LogInformation("Sending email");
                    await client.SendAsync(emailMessage);
                    _logger?.LogInformation("Email sent successfully");
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to send email");
                    throw;
                }
                finally
                {
                    await client.DisconnectAsync(true);
                    client.Dispose();
                }
            }
        }
        
    }
}
