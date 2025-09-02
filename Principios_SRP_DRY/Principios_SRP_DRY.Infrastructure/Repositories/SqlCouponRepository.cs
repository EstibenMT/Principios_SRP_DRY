using Microsoft.Data.SqlClient;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Infrastructure.Repositories
{
    public sealed class SqlCouponRepository : ICouponRepository
    {
        private readonly string _connectionString;
        public SqlCouponRepository(string cs) => _connectionString = cs;

        public async Task<Coupon?> GetByCodeAsync(string code)
        {
            await using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();
            const string sql = @"SELECT Code, DiscountPercent, MinSubtotal, AllowedCategory, ExpiresAt 
                             FROM Coupons WHERE Code=@code";
            await using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@code", code);
            using var r = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);
            if (!await r.ReadAsync()) return null;

            return new Coupon
            {
                Code = r.GetString(0),
                DiscountPercent = r.GetDecimal(1),
                MinSubtotal = r.GetDecimal(2),
                AllowedCategory = r.IsDBNull(3) ? null : r.GetString(3),
                ExpiresAt = r.GetDateTime(4)
            };
        }
    }
}
