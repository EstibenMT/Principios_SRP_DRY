using Principios_SRP_DRY.Aplication.Dto.Mappings;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Aplication.Interfaces.IServices;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using Principios_SRP_DRY.Domain.Entities;
using Principios_SRP_DRY.Aplication.Interfaces.IProviders.Principios_SRP_DRY.Aplication.Interfaces;

namespace Principios_SRP_DRY.Aplication.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly INotificationService _notification;
        private readonly ITaxPolicyProvider _taxProvider;

        public OrderService(IOrderRepository repository,
                            INotificationService notification,
                            ITaxPolicyProvider taxProvider)
            => (_repository, _notification, _taxProvider) = (repository, notification, taxProvider);

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
        {
            var categories = dto.Items.Select(i => i.Category);
            var policy = await _taxProvider.BuildAsync(dto.Country!, DateTime.UtcNow, categories!);

            var orderItems = dto.Items.ToEntities();
            var order = new Order(dto.CustomerEmail, dto.Country!, orderItems, policy);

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

            order.UpdateEmail(dto.NewEmail);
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
