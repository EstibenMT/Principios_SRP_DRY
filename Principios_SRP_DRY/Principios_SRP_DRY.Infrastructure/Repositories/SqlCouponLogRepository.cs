using Microsoft.Data.SqlClient;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using Principios_SRP_DRY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Infrastructure.Repositories
{
    public sealed class SqlCouponLogRepository : ICouponLogRepository
    {
        private readonly string _connectionString;
        public SqlCouponLogRepository(string connectionString) => _connectionString = connectionString;

        public async Task AddAsync(CouponLog couponLog)
        {
            await using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();
            const string sql = @"INSERT INTO CouponLogs (Code, Email, AppliedAt, Subtotal, Discounted)
                             VALUES (@c,@e,@at,@s,@d)";
            await using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@c", couponLog.Code);
            cmd.Parameters.AddWithValue("@e", couponLog.Email);
            cmd.Parameters.AddWithValue("@at", couponLog.AppliedAt);
            cmd.Parameters.AddWithValue("@s", couponLog.Subtotal);
            cmd.Parameters.AddWithValue("@d", couponLog.Discounted);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
