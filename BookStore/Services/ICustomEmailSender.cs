using Microsoft.AspNetCore.Identity.UI.Services;

namespace BookStore.Services
{
    public interface ICustomEmailSender:IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
        Task SendPdfAsync(string email, string subject, List<string> pdfPaths);
    }
}
