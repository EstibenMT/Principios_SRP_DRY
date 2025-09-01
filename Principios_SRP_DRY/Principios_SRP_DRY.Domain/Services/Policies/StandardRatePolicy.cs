using Principios_SRP_DRY.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Services.Policies
{
    public sealed class StandardRatePolicy : ITaxPolicy
    {
        private readonly decimal _rate;
        public StandardRatePolicy(decimal rate) => _rate = rate;
        public decimal Calculate(decimal subtotal, TaxContext ctx) => subtotal * _rate;
    }
}
