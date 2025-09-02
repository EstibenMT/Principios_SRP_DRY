using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public sealed class Coupon
    {
        public string Code { get; init; } = default!;
        public decimal DiscountPercent { get; init; }
        public decimal MinSubtotal { get; init; }
        public string? AllowedCategory { get; init; }
        public DateTime ExpiresAt { get; init; }
    }
}
