using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.CapaDeErrores
{
    public class CouponManager
    {
        private readonly string _connectionString;

        public CouponManager(IConfiguration configuration)
        {
            _connectionString = "Server=.;Database=Shop;Trusted_Connection=True;";
        }

        public async Task<(bool Success, string? Error, string Code, decimal Subtotal, decimal Total)> ApplyCouponAsync(
            string code, string email, List<(int productId, string category, int qty, decimal price)> items)
        {
            await using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();

            // 1) Buscar cupón
            var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT Code, DiscountPercent, MinSubtotal, AllowedCategory, ExpiresAt
                                FROM Coupons WHERE Code=@code";
            cmd.Parameters.AddWithValue("@code", code);

            string? allowed = null;
            decimal discount = 0, minSubtotal = 0;
            DateTime expiresAt = DateTime.UtcNow;

            await using (var r = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow))
            {
                if (!await r.ReadAsync())
                    return (false, "Cupón no existe", code, 0, 0);

                code = r.GetString(0);
                discount = r.GetDecimal(1);
                minSubtotal = r.GetDecimal(2);
                allowed = r.IsDBNull(3) ? null : r.GetString(3);
                expiresAt = r.GetDateTime(4);
            }

            // 2) Validaciones
            if (DateTime.UtcNow > expiresAt)
                return (false, "Cupón vencido", code, 0, 0);

            var subtotal = items.Sum(i => i.price * i.qty);
            if (subtotal < minSubtotal)
                return (false, "Subtotal insuficiente", code, 0, 0);

            if (allowed is not null && items.All(i => i.category != allowed))
                return (false, "Categoría no permitida", code, 0, 0);

            // 3) Calcular descuento
            var discounted = subtotal * (1 - discount);

            // 4) Guardar aplicación
            var logCmd = con.CreateCommand();
            logCmd.CommandText = @"INSERT INTO CouponLogs (Code, Email, AppliedAt, Subtotal, Discounted)
                                   VALUES (@c,@e,@at,@s,@d)";
            logCmd.Parameters.AddWithValue("@c", code);
            logCmd.Parameters.AddWithValue("@e", email);
            logCmd.Parameters.AddWithValue("@at", DateTime.UtcNow);
            logCmd.Parameters.AddWithValue("@s", subtotal);
            logCmd.Parameters.AddWithValue("@d", discounted);
            await logCmd.ExecuteNonQueryAsync();

            // 5) Enviar correo (esto lo puedes abstraer luego con IEmailSender)
            using var smtp = new SmtpClient("smtp.local");
            await smtp.SendMailAsync("no-reply@shop.com", email,
                "Cupón aplicado",
                $"Cupón: {code}\nSubtotal: {subtotal}\nTotal con descuento: {discounted}");

            return (true, null, code, subtotal, discounted);
        }
    }
}
