using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IRepository
{
    public interface IOrderRepository
    {
        Task SaveAsync(Order order);
        Task DeleteAsync(int orderId);
        Task UpdateEmailAsync(int orderId, string newEmail);
        Task<Order?> GetByIdAsync(int orderId);
    }
}
