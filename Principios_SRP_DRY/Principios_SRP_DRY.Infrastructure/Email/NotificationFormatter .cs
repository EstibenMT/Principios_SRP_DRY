using Principios_SRP_DRY.Aplication.Interfaces.IGateways;
using Principios_SRP_DRY.Domain.Entities;

namespace Principios_SRP_DRY.Infrastructure.Email
{
    public sealed class NotificationFormatter : INotificationFormatter
    {
        public (string subject, string body) OrderCreated(Order order)
            => ("Confirmación de pedido",
                $"Subtotal: {order.Subtotal}, Impuesto: {order.Tax}, Total: {order.Total}");

        public (string subject, string body) OrderCancelled(int orderId)
            => ("Orden cancelada", $"Orden {orderId} cancelada correctamente");

        public (string subject, string body) OrderEmailUpdated(int orderId, string newEmail)
            => ("Correo de orden actualizado", $"Orden {orderId} ahora está asociada al correo {newEmail}");

        public (string subject, string body) CouponApplied(string code, decimal subtotal, decimal total)
            => ($"Cupón {code} aplicado", $"Subtotal: {subtotal}\nTotal con descuento: {total}");
    }
}
