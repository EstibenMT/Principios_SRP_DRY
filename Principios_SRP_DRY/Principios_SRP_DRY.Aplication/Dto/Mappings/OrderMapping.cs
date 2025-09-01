using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Domain.Entities;
using Principios_SRP_DRY.Domain.Interfaces;

namespace Principios_SRP_DRY.Aplication.Dto.Mappings
{
    /// <summary>
    /// Métodos de extensión para mapear DTOs ↔ Entidades de Dominio.
    /// Coloca este archivo en Application para no “contaminar” Domain con DTOs.
    /// </summary>
    public static class OrderMappings
    {
        // ---------------------------
        // Entity -> DTO
        // ---------------------------
        public static OrderDto ToDto(this Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerEmail = order.CustomerEmail,
                Items = order.Items.ToDtos(),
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
                Category = item.Category,   // importante
                Quantity = item.Quantity,
                Price = item.Price
            };
        }

        public static List<OrderItemDto> ToDtos(this IEnumerable<OrderItem> items)
            => items.Select(i => i.ToDto()).ToList();

        // ---------------------------
        // DTO -> Entity
        // ---------------------------

        /// <summary>
        /// Mapea CreateOrderDto a Order (versión flexible).
        /// Requiere una ITaxPolicy (el OrderService la obtiene via ITaxPolicyProvider).
        /// </summary>
        public static Order ToEntity(this CreateOrderDto dto, ITaxPolicy policy)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto));
            if (string.IsNullOrWhiteSpace(dto.CustomerEmail))
                throw new ArgumentException("CustomerEmail is required", nameof(dto.CustomerEmail));
            if (string.IsNullOrWhiteSpace(dto.Country))
                throw new ArgumentException("Country is required", nameof(dto.Country));
            if (dto.Items is null || dto.Items.Count == 0)
                throw new ArgumentException("At least one item is required", nameof(dto.Items));

            var items = dto.Items.ToEntities();
            return new Order(dto.CustomerEmail, dto.Country, items, policy);
        }

        public static OrderItem ToEntity(this OrderItemDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto));
            if (string.IsNullOrWhiteSpace(dto.Category))
                throw new ArgumentException("Category is required", nameof(dto.Category));
            if (dto.Quantity <= 0) throw new ArgumentOutOfRangeException(nameof(dto.Quantity));

            return new OrderItem(dto.ProductId, dto.Category, dto.Quantity, dto.Price);
        }

        /// <summary>
        /// Extensión clave: convierte List/Enumerable de DTOs a entidades.
        /// Nota: usamos IEnumerable<T> para que funcione con List<T>, arrays, etc.
        /// </summary>
        public static List<OrderItem> ToEntities(this IEnumerable<OrderItemDto> items)
            => items.Select(i => i.ToEntity()).ToList();

        // ---------------------------
        // Helpers de actualización
        // ---------------------------

        /// <summary>
        /// Aplica el cambio de email usando la API del dominio (sin reflexión).
        /// </summary>
        public static void Apply(this UpdateOrderEmailDto dto, Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));
            if (dto is null) throw new ArgumentNullException(nameof(dto));
            order.UpdateEmail(dto.NewEmail);
        }
    }
}
