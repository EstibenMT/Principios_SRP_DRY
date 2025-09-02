using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IServices
{
    public interface INotificationService
    {
        Task SendOrderCreatedAsync(Order order);
        Task SendOrderCancelledAsync(int orderId);
        Task SendOrderEmailUpdatedAsync(int orderId, string newEmail);
        Task SendCouponAppliedAsync(string to, string code, decimal subtotal, decimal total);
    }
}
