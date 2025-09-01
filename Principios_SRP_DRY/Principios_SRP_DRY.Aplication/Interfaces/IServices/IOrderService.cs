using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;

namespace Principios_SRP_DRY.Aplication.Interfaces.IServices
{
    public interface IOrderService
    {
        Task<OrderDto?> GetOrderByIdAsync(int orderId);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
        Task CancelOrderAsync(int orderId);
        Task<OrderDto?> UpdateOrderEmailAsync(UpdateOrderEmailDto dto);
    }
}
