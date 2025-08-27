using Microsoft.AspNetCore.Mvc;
using Principios_SRP_DRY.CapaDeErrores;

namespace Principios_SRP_DRY.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderManager _orderManager;

    public OrdersController()
    {
        // Instancia directa (sin DI ni DTOs, como pediste)
        _orderManager = new OrderManager();
    }

    // Crear una orden recibiendo parámetros
    [HttpPost("create")]
    public IActionResult CreateOrder(
        string email,
        [FromQuery] List<string> productIds,
        [FromQuery] List<int> quantities,
        [FromQuery] List<decimal> prices)
    {
        if (productIds.Count != quantities.Count || productIds.Count != prices.Count)
            return BadRequest("Las listas de productos, cantidades y precios deben tener la misma longitud.");

        var items = new List<(string productId, int qty, decimal price)>();
        for (int i = 0; i < productIds.Count; i++)
        {
            items.Add((productIds[i], quantities[i], prices[i]));
        }

        _orderManager.CreateOrder(email, items);

        return Ok($"Orden creada para {email}");
    }

    // Cancelar orden
    [HttpDelete("cancel/{orderId}")]
    public IActionResult CancelOrder(int orderId)
    {
        _orderManager.CancelOrder(orderId);
        return Ok($"Orden {orderId} cancelada");
    }

    // Actualizar correo
    [HttpPut("update-email/{orderId}")]
    public IActionResult UpdateOrderEmail(int orderId, string newEmail)
    {
        _orderManager.UpdateOrderEmail(orderId, newEmail);
        return Ok($"Orden {orderId} actualizada con nuevo correo: {newEmail}");
    }
}
