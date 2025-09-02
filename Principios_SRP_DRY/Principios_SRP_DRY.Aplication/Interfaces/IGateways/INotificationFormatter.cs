using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IGateways
{
    public interface INotificationFormatter
    {
        (string subject, string body) OrderCreated(Order order);
        (string subject, string body) OrderCancelled(int orderId);
        (string subject, string body) OrderEmailUpdated(int orderId, string newEmail);
        (string subject, string body) CouponApplied(string code, decimal subtotal, decimal total);
    }
}
