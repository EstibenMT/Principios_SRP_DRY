using Principios_SRP_DRY.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Services.Policies
{
    public sealed class CompositeTaxPolicy : ITaxPolicy
    {
        private readonly IReadOnlyList<ITaxPolicy> _policies;
        public CompositeTaxPolicy(params ITaxPolicy[] policies) => _policies = policies;

        public decimal Calculate(decimal subtotal, TaxContext ctx)
            => _policies.Sum(p => p.Calculate(subtotal, ctx));
    }
}
