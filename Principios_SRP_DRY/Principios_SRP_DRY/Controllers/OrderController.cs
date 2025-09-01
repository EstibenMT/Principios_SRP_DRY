using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Principios_SRP_DRY.Aplication.Dto.RequestDto;
using Principios_SRP_DRY.Aplication.Dto;
using Principios_SRP_DRY.Aplication.Services;
using Principios_SRP_DRY.Aplication.Interfaces.IServices;

namespace Principios_SRP_DRY.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound(new { Message = $"No se encontró la orden con Id {id}" });

            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdOrder = await _orderService.CreateOrderAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdOrder.Id }, createdOrder);
        }

        [HttpPut("email")]
        public async Task<ActionResult<OrderDto>> UpdateOrderEmail([FromBody] UpdateOrderEmailDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedOrder = await _orderService.UpdateOrderEmailAsync(dto);
            if (updatedOrder == null)
                return NotFound(new { Message = $"No se encontró la orden con Id {dto.OrderId}" });

            return Ok(updatedOrder);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            await _orderService.CancelOrderAsync(id);
            return NoContent();
        }
    }
}
