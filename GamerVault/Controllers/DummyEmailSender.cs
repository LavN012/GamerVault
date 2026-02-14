// Place this in a folder like /Utilities or /Services
using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Threading.Tasks;

namespace GamerVault.Utilities
{
    public class DummyEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // For development: just log the email
            Console.WriteLine($"[Email] To: {email}, Subject: {subject}, Body: {htmlMessage}");
            return Task.CompletedTask;
        }
    }
}
