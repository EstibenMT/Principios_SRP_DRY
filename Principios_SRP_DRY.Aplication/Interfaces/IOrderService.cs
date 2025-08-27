using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto?> GetOrderByIdAsync(int orderId);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
        Task CancelOrderAsync(int orderId);
        Task<OrderDto?> UpdateOrderEmailAsync(UpdateOrderEmailDto dto);
    }
}
