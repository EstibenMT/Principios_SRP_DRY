using Principios_SRP_DRY.Aplication.Interfaces.IGateways;
using Principios_SRP_DRY.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Infrastructure.Email
{
    public sealed class SmtpEmailSender : IEmailSender
    {
        private readonly string _smtpServer;
        public SmtpEmailSender(string smtpServer) => _smtpServer = smtpServer;

        public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
        {
            using var smtp = new SmtpClient(_smtpServer);
            await smtp.SendMailAsync(message.From, message.To, message.Subject, message.Body);
        }
    }
}
