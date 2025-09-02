using Principios_SRP_DRY.Aplication.Dto.Response;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Dto.Mappings
{
    public static class CouponMapping
    {
        public static ApplyCouponResponseDto ToResponse(this Coupon coupon, decimal subtotal, decimal total)
        {
            return new ApplyCouponResponseDto
            {
                IsSuccess = true,
                Error = null,
                Subtotal = subtotal,
                DiscountPercent = coupon.DiscountPercent,
                Total = total
            };
        }

        public static ApplyCouponResponseDto ToErrorResponse(string error)
        {
            return new ApplyCouponResponseDto
            {
                IsSuccess = false,
                Error = error,
                Subtotal = 0,
                DiscountPercent = 0,
                Total = 0
            };
        }
    }
}
