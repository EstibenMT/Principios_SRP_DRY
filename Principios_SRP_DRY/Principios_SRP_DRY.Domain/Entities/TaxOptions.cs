using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public sealed class TaxOptions
    {
        public decimal DefaultStandardRate { get; set; } = 0.19m;
        public Dictionary<string, decimal> DefaultReducedRatesByCategory { get; set; } = new();
    }
}
