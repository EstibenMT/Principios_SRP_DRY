using Principios_SRP_DRY.Aplication.Dto.Mappings;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Aplication.Dto.Response;
using Principios_SRP_DRY.Aplication.Interfaces.IProviders;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using Principios_SRP_DRY.Aplication.Interfaces.IServices;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Services
{
    public sealed class CouponService : ICouponService
    {
        private readonly ICouponRepository _coupons;
        private readonly ICouponLogRepository _logs;
        private readonly ICouponValidator _validator;
        private readonly INotificationService _notify;

        public CouponService(ICouponRepository coupons, ICouponLogRepository logs,
                             ICouponValidator validator, INotificationService notify)
            => (_coupons, _logs, _validator, _notify) = (coupons, logs, validator, notify);

        public async Task<ApplyCouponResponseDto> ApplyAsync(ApplyCouponRequestDto req)
        {
            var coupon = await _coupons.GetByCodeAsync(req.Code);
            if (coupon is null)
                return CouponMapping.ToErrorResponse("Cupón no existe");

            var now = DateTime.UtcNow;
            var (ok, reason) = _validator.Validate(coupon, req.Items, now);
            if (!ok)
                return CouponMapping.ToErrorResponse(reason!);

            var subtotal = req.Items.Sum(i => i.Price * i.Quantity);
            var total = subtotal * (1 - coupon.DiscountPercent);

            await _logs.AddAsync(new CouponLog (
                coupon.Code,
                req.Email,
                now,
                subtotal,
                total
            ));

            await _notify.SendCouponAppliedAsync(req.Email, coupon.Code, subtotal, total);

            return coupon.ToResponse(subtotal, total);
        }
    }
}
