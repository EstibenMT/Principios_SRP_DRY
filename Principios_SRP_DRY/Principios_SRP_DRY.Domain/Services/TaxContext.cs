using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Services
{
    public sealed class TaxContext
    {
        public string CountryCode { get; }
        public DateTime Date { get; }
        public IReadOnlyCollection<(int ProductId, string Category, decimal Price, int Qty)> Items { get; }

        public TaxContext(string countryCode, DateTime date,
            IReadOnlyCollection<(int ProductId, string Category, decimal Price, int Qty)> items)
        {
            CountryCode = countryCode;
            Date = date;
            Items = items;
        }
    }
}
