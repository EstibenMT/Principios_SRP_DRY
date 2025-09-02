using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IProviders
{
    public interface ICouponValidator
    {
        (bool ok, string? reason) Validate(Coupon coupon, IEnumerable<OrderItemDto> items, DateTime now);
    }
}
