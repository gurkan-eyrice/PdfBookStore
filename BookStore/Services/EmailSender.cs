using BookStore.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;


namespace BookStore.Services
{
    public class EmailSender : ICustomEmailSender
    {
        private readonly EmailSettings _emailSettings;

        public EmailSender(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {

            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
            mimeMessage.To.Add(new MailboxAddress("User", email));
            mimeMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = htmlMessage
            };
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Timeout = 60000;
                smtpClient.Connect(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                smtpClient.Authenticate(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                await smtpClient.SendAsync(mimeMessage);
                smtpClient.Disconnect(true);
            }
        }
        public async Task SendPdfAsync(string email, string subject, List<string> pdfPaths)
        {

            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
            mimeMessage.To.Add(new MailboxAddress("User", email));
            mimeMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = "<p>Thank you for your order. Your purchased books are attached below.</p>"
            };

            // PDF Dosyaları
            foreach (var pdfPath in pdfPaths)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", pdfPath.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    var fileBytes = await File.ReadAllBytesAsync(filePath);
                    bodyBuilder.Attachments.Add(Path.GetFileName(filePath), fileBytes, ContentType.Parse("application/pdf"));
                }
            }

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Timeout = 60000;
                smtpClient.Connect(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                smtpClient.Authenticate(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                await smtpClient.SendAsync(mimeMessage);
                smtpClient.Disconnect(true);
            }
        }
    }
}
