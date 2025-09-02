using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Aplication.Dto.Response;
using Principios_SRP_DRY.Aplication.Interfaces.IServices;

namespace Principios_SRP_DRY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _service;
        public CouponController(ICouponService service) => _service = service;

        [HttpPost("apply")]
        public async Task<ActionResult<ApplyCouponResponseDto>> Apply([FromBody] ApplyCouponRequestDto req)
        {
            var result = await _service.ApplyAsync(req);
            return result.IsSuccess ? Ok(result) : BadRequest(result.Error);
        }
    }
}
