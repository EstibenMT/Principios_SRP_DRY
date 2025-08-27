using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Domain.Entities;

namespace Principios_SRP_DRY.Aplication.Dto.Mappings
{
    public static class OrderMapping
    {
        public static OrderDto ToDto(this Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerEmail = order.CustomerEmail,
                Items = order.Items.Select(i => i.ToDto()).ToList(),
                Subtotal = order.Subtotal,
                Tax = order.Tax,
                Total = order.Total
            };
        }

        public static OrderItemDto ToDto(this OrderItem item)
        {
            return new OrderItemDto
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            };
        }

        public static Order ToEntity(this CreateOrderDto dto)
        {
            var items = dto.Items.Select(i => i.ToEntity()).ToList();
            return new Order(dto.CustomerEmail, items);
        }

        public static OrderItem ToEntity(this OrderItemDto dto)
        {
            return new OrderItem(dto.ProductId, dto.Quantity, dto.Price);
        }

        public static void UpdateEmail(this Order order, UpdateOrderEmailDto dto)
        {
            typeof(Order)
                .GetProperty(nameof(Order.CustomerEmail))?
                .SetValue(order, dto.NewEmail);
        }
    }
}
