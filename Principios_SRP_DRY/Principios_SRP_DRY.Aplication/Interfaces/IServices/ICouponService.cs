using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Aplication.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IServices
{
    public interface ICouponService
    {
        Task<ApplyCouponResponseDto> ApplyAsync(ApplyCouponRequestDto req);
    }
}
