using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Principios_SRP_DRY.Domain.Entities;
using Principios_SRP_DRY.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Infrastructure.Repositories
{
    public class SqlOrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public SqlOrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionStrings:DefaultConnection")!;
        }

        public async Task SaveAsync(Order order)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            foreach (var item in order.Items)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "INSERT INTO Orders (Email, ProductId, Quantity, Price) VALUES (@Email, @ProductId, @Qty, @Price)";
                cmd.Parameters.AddWithValue("@Email", order.CustomerEmail);
                cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                cmd.Parameters.AddWithValue("@Price", item.Price);

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DeleteAsync(int orderId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Orders WHERE OrderId=@OrderId";
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateEmailAsync(int orderId, string newEmail)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Orders SET Email=@Email WHERE OrderId=@OrderId";
            cmd.Parameters.AddWithValue("@Email", newEmail);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<Order?> GetByIdAsync(int orderId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Email FROM Orders WHERE OrderId=@OrderId";
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var email = reader.GetString(0);
                return new Order(email, new List<OrderItem>());
            }

            return null;
        }
    }
}
