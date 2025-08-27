using System.Net.Mail;
using Microsoft.Data.SqlClient;

namespace Principios_SRP_DRY.CapaDeErrores
{
    public class OrderManager
    {
        private SqlConnection _connection = new("Server=.;Database=Shop;Trusted_Connection=True;");
        // ANTIPATRÓN: Hardcoded connection string → Magic Value / No configuración externa

        public void CreateOrder(string email, List<(string productId, int qty, decimal price)> items)
        {
            // Guardar en DB
            _connection.Open(); // ANTIPATRÓN: Resource Leak (Fuga de recursos --> sin using)
            foreach (var item in items)
            {
                var cmd = _connection.CreateCommand();
                cmd.CommandText = $"INSERT INTO Orders (Email, ProductId, Quantity, Price) " +
                                  $"VALUES ('{email}', '{item.productId}', {item.qty}, {item.price})";
                cmd.ExecuteNonQuery();
                // ANTIPATRÓN: SQL Injection (strings concatenados)
            }
            _connection.Close();

            // Calcular impuestos
            decimal subtotal = items.Sum(i => i.price * i.qty);
            decimal tax = subtotal * 0.19m; // ANTIPATRÓN: Magic Number
            decimal total = subtotal + tax;

            // Enviar correo
            var smtp = new SmtpClient("mail.servidor.com");
            smtp.Send("noreply@shop.com", email, "Confirmación de pedido",
                      $"Subtotal: {subtotal}, Impuesto: {tax}, Total: {total}");
            // ANTIPATRÓN: Acoplamiento fuerte (infra directa, sin interfaces)

            Console.WriteLine($"Orden creada para {email}, total {total}");
            // ANTIPATRÓN: Logging disperso
        }

        public void CancelOrder(int orderId)
        {
            // ❌ Aquí empieza la violación de DRY (duplicación innecesaria de lógica)

            _connection.Open(); // ANTIPATRÓN: mismo código duplicado que en CreateOrder
            var cmd = _connection.CreateCommand();
            cmd.CommandText = $"DELETE FROM Orders WHERE OrderId={orderId}";
            cmd.ExecuteNonQuery();
            _connection.Close();

            // Duplicación: se repite lógica de impuestos, aunque no se necesita aquí
            // (ejemplo exagerado para mostrar DRY roto)
            decimal subtotal = 100;
            decimal tax = subtotal * 0.19m;  // ANTIPATRÓN: lógica repetida
            decimal total = subtotal + tax;  // ANTIPATRÓN: código sin sentido y duplicado

            // Duplicación: también se repite envío de email, casi igual que en CreateOrder
            var smtp = new SmtpClient("mail.servidor.com");
            smtp.Send("noreply@shop.com", "admin@shop.com", "Orden cancelada",
                      $"Orden {orderId} cancelada. Subtotal {subtotal}, Impuesto {tax}, Total {total}");
            // ANTIPATRÓN: código duplicado de email → violación DRY
        }

        public void UpdateOrderEmail(int orderId, string newEmail)
        {
            // Duplicación: nuevamente el mismo patrón de DB abierto / cerrado
            _connection.Open();
            var cmd = _connection.CreateCommand();
            cmd.CommandText = $"UPDATE Orders SET Email='{newEmail}' WHERE OrderId={orderId}";
            cmd.ExecuteNonQuery();
            _connection.Close();

            // Otra vez repetimos la lógica de impuestos sin necesidad
            decimal subtotal = 200;
            decimal tax = subtotal * 0.19m; // ANTIPATRÓN: lógica duplicada
            decimal total = subtotal + tax;

            // Y otra vez enviamos un correo con el mismo formato
            var smtp = new SmtpClient("mail.servidor.com");
            smtp.Send("noreply@shop.com", newEmail, "Correo de orden actualizado",
                      $"Orden {orderId} ahora con correo {newEmail}. Total {total}");
            // ANTIPATRÓN: duplicación → misma estructura de email repetida en 3 métodos
        }
    }
}
