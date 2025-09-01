using Microsoft.Data.SqlClient;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using Principios_SRP_DRY.Domain.Entities;
using System.Data;
using Principios_SRP_DRY.Aplication.Interfaces.IProviders.Principios_SRP_DRY.Aplication.Interfaces;

namespace Principios_SRP_DRY.Infrastructure.Persistence
{
    public sealed class SqlOrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public SqlOrderRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task SaveAsync(Order order)
        {
            ArgumentNullException.ThrowIfNull(order);

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var tx = await connection.BeginTransactionAsync();

            try
            {
                // 1) Insertar cabecera
                const string insertOrderSql = @"
                                INSERT INTO Orders (Email, CountryCode, CreatedAt, Tax)
                                OUTPUT INSERTED.OrderId
                                VALUES (@Email, @CountryCode, @CreatedAt, @Tax);";

                await using var insertOrderCmd = new SqlCommand(insertOrderSql, connection, (SqlTransaction)tx);
                insertOrderCmd.Parameters.AddWithValue("@Email", order.CustomerEmail);
                insertOrderCmd.Parameters.AddWithValue("@CountryCode", order.CountryCode);
                insertOrderCmd.Parameters.AddWithValue("@CreatedAt", order.CreatedAt);
                insertOrderCmd.Parameters.AddWithValue("@Tax", order.Tax);

                var newOrderIdObj = await insertOrderCmd.ExecuteScalarAsync();
                var newOrderId = Convert.ToInt32(newOrderIdObj);

                const string insertItemSql = @"
                                INSERT INTO OrderItems (OrderId, ProductId, Category, Quantity, Price)
                                VALUES (@OrderId, @ProductId, @Category, @Qty, @Price);";

                foreach (var item in order.Items)
                {
                    await using var insertItemCmd = new SqlCommand(insertItemSql, connection, (SqlTransaction)tx);
                    insertItemCmd.Parameters.AddWithValue("@OrderId", newOrderId);
                    insertItemCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                    insertItemCmd.Parameters.AddWithValue("@Category", item.Category);
                    insertItemCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                    insertItemCmd.Parameters.AddWithValue("@Price", item.Price);
                    await insertItemCmd.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteAsync(int orderId)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var tx = await connection.BeginTransactionAsync();

            try
            {
                // Primero los items (FK)
                const string deleteItemsSql = "DELETE FROM OrderItems WHERE OrderId=@OrderId;";
                await using (var cmd = new SqlCommand(deleteItemsSql, connection, (SqlTransaction)tx))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    await cmd.ExecuteNonQueryAsync();
                }

                const string deleteOrderSql = "DELETE FROM Orders WHERE OrderId=@OrderId;";
                await using (var cmd = new SqlCommand(deleteOrderSql, connection, (SqlTransaction)tx))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    await cmd.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateEmailAsync(int orderId, string newEmail)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql = "UPDATE Orders SET Email=@Email WHERE OrderId=@OrderId;";
            await using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Email", newEmail);
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<Order?> GetByIdAsync(int orderId)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // 1) Leer cabecera
            const string getOrderSql = @"
                            SELECT Email, CountryCode, CreatedAt
                            FROM Orders
                            WHERE OrderId = @OrderId;";

            string? email = null;
            string? country = null;
            DateTime createdAt = default;
            decimal tax = 0m;

            await using (var cmd = new SqlCommand(getOrderSql, connection))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);

                if (!await reader.ReadAsync())
                    return null;

                email = reader.GetString(0);
                country = reader.GetString(1);
                createdAt = reader.GetDateTime(2);
                tax = reader.GetDecimal(3);
            }

            // 2) Leer items
            const string getItemsSql = @"
                            SELECT ProductId, Category, Quantity, Price
                            FROM OrderItems
                            WHERE OrderId = @OrderId;";

            var items = new List<OrderItem>();
            await using (var cmd = new SqlCommand(getItemsSql, connection))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var productId = reader.GetInt32(0);
                    var category = reader.GetString(1);
                    var qty = reader.GetInt32(2);
                    var price = reader.GetDecimal(3);

                    items.Add(new OrderItem(productId, category, qty, price));
                }
            }
            var categories = items.Select(i => i.Category);
            var order = new Order(email!, country!, items, tax);

            return order;
        }
    }
}
