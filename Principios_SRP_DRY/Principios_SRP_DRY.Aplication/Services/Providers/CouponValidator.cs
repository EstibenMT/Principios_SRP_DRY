using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Aplication.Interfaces.IProviders;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Services.Providers
{
    public sealed class CouponValidator : ICouponValidator
    {
        public (bool ok, string? reason) Validate(Coupon c, IEnumerable<OrderItemDto> items, DateTime now)
        {
            if (now > c.ExpiresAt) return (false, "Cupón vencido");
            var subtotal = items.Sum(i => i.Price * i.Quantity);
            if (subtotal < c.MinSubtotal) return (false, "Subtotal insuficiente");
            if (!string.IsNullOrWhiteSpace(c.AllowedCategory) &&
                items.All(i => i.Category != c.AllowedCategory))
                return (false, "Categoría no permitida");
            return (true, null);
        }
    }
}
