using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IRepository
{
    public interface ITaxSettingsRepository
    {
        // Ejemplos: tasas por país, por categoría y vigentes a la fecha
        Task<decimal?> GetStandardRateAsync(string countryCode, DateTime at);
        Task<decimal?> GetReducedRateAsync(string countryCode, string category, DateTime at);
    }
}
