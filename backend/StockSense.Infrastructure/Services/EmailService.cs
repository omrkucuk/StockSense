using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using StockSense.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private async Task SendMessageAsync(MimeMessage message)
        {
            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _configuration["Email:SmtpHost"],
                int.Parse(_configuration["Email:SmtpPort"]!),
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _configuration["Email:Username"],
                _configuration["Email:Password"]);

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_configuration["Email:From"]));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            await SendMessageAsync(message);
        }

        public async Task SendDailyStockSummaryAsync(string to, string htmlBody)
        {
            await SendAsync(to, $"Daily Stock Summary - {DateTime.Now:dd/MM/yyyy}", htmlBody);
        }

        public async Task SendLowStockAlertAsync(string to, IEnumerable<string> productNames)
        {
            var productList = string.Join("", productNames.Select(p => $"<li>{p}</li>"));

            var body = $@"
            <h2>⚠️ Critical Stock Alert</h2>
            <p>The following products have fallen below their critical stock levels:</p>
            <ul>{productList}</ul>
            <p>Please take action to restock these items.</p>";

            await SendAsync(to, "Critical Stock Alert - StockSense", body);
        }
    }
}
