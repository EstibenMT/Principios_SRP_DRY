using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Dto.Response
{
    public class ApplyCouponResponseDto
    {
        public bool IsSuccess { get; set; }
        public string? Error { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal Total { get; set; }
    }
}
