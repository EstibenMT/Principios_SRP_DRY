using Microsoft.Data.SqlClient;
using Principios_SRP_DRY.Aplication.Interfaces.IProviders.Principios_SRP_DRY.Aplication.Interfaces;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Infrastructure.Repositories
{
    public sealed class SqlTaxSettingsRepository : ITaxSettingsRepository
    {
        private readonly string _connectionString;

        public SqlTaxSettingsRepository(string connectionString, ITaxPolicyProvider taxProvider)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<decimal?> GetStandardRateAsync(string countryCode, DateTime at)
        {
            const string sql = @"
                SELECT TOP 1 Rate
                FROM TaxStandardRates
                WHERE CountryCode = @country AND EffectiveFrom <= @at
                ORDER BY EffectiveFrom DESC";

            await using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();

            await using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@country", countryCode);
            cmd.Parameters.AddWithValue("@at", at);

            var result = await cmd.ExecuteScalarAsync();
            return result == DBNull.Value ? null : (decimal?)Convert.ToDecimal(result);
        }

        public async Task<decimal?> GetReducedRateAsync(string countryCode, string category, DateTime at)
        {
            const string sql = @"
                SELECT TOP 1 Rate
                FROM TaxReducedRates
                WHERE CountryCode = @country 
                  AND Category = @category 
                  AND EffectiveFrom <= @at
                ORDER BY EffectiveFrom DESC";

            await using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();

            await using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@country", countryCode);
            cmd.Parameters.AddWithValue("@category", category);
            cmd.Parameters.AddWithValue("@at", at);

            var result = await cmd.ExecuteScalarAsync();
            return result == DBNull.Value ? null : (decimal?)Convert.ToDecimal(result);
        }
    }
}
