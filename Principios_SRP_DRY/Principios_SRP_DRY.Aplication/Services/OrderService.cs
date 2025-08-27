using Principios_SRP_DRY.Aplication.Dto.Mappings;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Aplication.Interfaces;
using Principios_SRP_DRY.Domain.Interfaces;

namespace Principios_SRP_DRY.Aplication.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly INotificationService _notification;

        public OrderService(IOrderRepository repository, INotificationService notification)
        {
            _repository = repository;
            _notification = notification;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
        {
            var order = dto.ToEntity();
            await _repository.SaveAsync(order);
            await _notification.SendOrderCreatedAsync(order);

            return order.ToDto();
        }

        public async Task CancelOrderAsync(int orderId)
        {
            await _repository.DeleteAsync(orderId);
            await _notification.SendOrderCancelledAsync(orderId);
        }

        public async Task<OrderDto?> UpdateOrderEmailAsync(UpdateOrderEmailDto dto)
        {
            var order = await _repository.GetByIdAsync(dto.OrderId);
            if (order == null) return null;

            order.UpdateEmail(dto);
            await _repository.UpdateEmailAsync(dto.OrderId, dto.NewEmail);
            await _notification.SendOrderEmailUpdatedAsync(dto.OrderId, dto.NewEmail);

            return order.ToDto();
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId)
        {
            var order = await _repository.GetByIdAsync(orderId);
            return order?.ToDto();
        }
    }
}
