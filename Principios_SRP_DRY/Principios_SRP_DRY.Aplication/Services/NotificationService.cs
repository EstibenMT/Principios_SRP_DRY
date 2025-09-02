using Principios_SRP_DRY.Aplication.Interfaces.IGateways;
using Principios_SRP_DRY.Aplication.Interfaces.IServices;
using Principios_SRP_DRY.Domain.Entities;
using Principios_SRP_DRY.Domain.ValueObjects;

namespace Principios_SRP_DRY.Aplication.Services
{
    public class NotificationService : INotificationService
    {
        private readonly NotificationOptions _options;
        private readonly IEmailSender _sender;
        private readonly INotificationFormatter _formatter;

        // Recibe el from por DI (lo inyectaremos desde Program.cs)

        public NotificationService(NotificationOptions options,
                                   IEmailSender sender,
                                   INotificationFormatter formatter)
            => (_options, _sender, _formatter) = (options, sender, formatter);

        public Task SendOrderCreatedAsync(Order order)
        {
            var (subject, body) = _formatter.OrderCreated(order);
            return _sender.SendAsync(new EmailMessage(_options.FromAddress, order.CustomerEmail, subject, body));
        }

        public Task SendOrderCancelledAsync(int orderId)
        {
            var (subject, body) = _formatter.OrderCancelled(orderId);
            return _sender.SendAsync(new EmailMessage(_options.FromAddress, _options.AdminEmail, subject, body));
        }

        public Task SendOrderEmailUpdatedAsync(int orderId, string newEmail)
        {
            var (subject, body) = _formatter.OrderEmailUpdated(orderId, newEmail);
            return _sender.SendAsync(new EmailMessage(_options.FromAddress, newEmail, subject, body));
        }

        public Task SendCouponAppliedAsync(string to, string code, decimal subtotal, decimal total)
        {
            var (subject, body) = _formatter.CouponApplied(code, subtotal, total);
            return _sender.SendAsync(
                new EmailMessage(
                    _options.FromAddress,
                    to,
                    subject,
                    body
                )
            );
        }
    }
}
