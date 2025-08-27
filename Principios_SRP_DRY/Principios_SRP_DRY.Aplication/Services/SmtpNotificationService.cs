using Microsoft.Extensions.Configuration;
using Principios_SRP_DRY.Aplication.Interfaces;
using Principios_SRP_DRY.Domain.Entities;
using System.Net.Mail;

namespace Principios_SRP_DRY.Aplication.Services
{
    public class SmtpNotificationService : INotificationService
    {
        private readonly string _fromAddress;
        private readonly string _smtpServer;

        public SmtpNotificationService(IConfiguration configuration)
        {
            _smtpServer = configuration["SmtpSettings:Server"]!;
            _fromAddress = configuration["SmtpSettings:FromAddress"]!;
        }

        public Task SendOrderCreatedAsync(Order order)
        {
            var subject = "Confirmación de pedido";
            var body = $"Subtotal: {order.Subtotal}, Impuesto: {order.Tax}, Total: {order.Total}";
            return SendEmailAsync(order.CustomerEmail, subject, body);
        }

        public Task SendOrderCancelledAsync(int orderId)
        {
            var subject = "Orden cancelada";
            var body = $"Orden {orderId} cancelada correctamente";
            return SendEmailAsync("admin@shop.com", subject, body);
        }

        public Task SendOrderEmailUpdatedAsync(int orderId, string newEmail)
        {
            var subject = "Correo de orden actualizado";
            var body = $"Orden {orderId} ahora está asociada al correo {newEmail}";
            return SendEmailAsync(newEmail, subject, body);
        }

        private async Task SendEmailAsync(string to, string subject, string body)
        {
            using var smtp = new SmtpClient(_smtpServer);
            await smtp.SendMailAsync(_fromAddress, to, subject, body);
        }
    }
}
