using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Principios_SRP_DRY.Aplication.Services;
using Principios_SRP_DRY.CapaDeErrores;
using System.Data;
using System.Net.Mail;

namespace Principios_SRP_DRY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasCouponController : ControllerBase
    {
        private readonly CouponManager? _couponManager;

        [HttpPost("apply")]
        public async Task<IActionResult> ApplyCoupon(
            string code,
            string email,
            [FromBody] List<(int productId, string category, int qty, decimal price)> items)
        {
            var result = await _couponManager!.ApplyCouponAsync(code, email, items);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok(new { result.Code, result.Subtotal, result.Total });
        }
    }
}
