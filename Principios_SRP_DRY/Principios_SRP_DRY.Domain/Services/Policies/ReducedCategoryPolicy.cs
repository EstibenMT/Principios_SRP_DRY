using Principios_SRP_DRY.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Services.Policies
{
    public sealed class ReducedCategoryPolicy : ITaxPolicy
    {
        private readonly string _category;
        private readonly decimal _reducedRate;
        private readonly ITaxPolicy _basePolicy;

        public ReducedCategoryPolicy(string category, decimal reducedRate, ITaxPolicy basePolicy)
        {
            _category = category;
            _reducedRate = reducedRate;
            _basePolicy = basePolicy;
        }

        public decimal Calculate(decimal subtotal, TaxContext ctx)
        {
            var reducedSubtotal = ctx.Items
                .Where(i => string.Equals(i.Category, _category, StringComparison.OrdinalIgnoreCase))
                .Sum(i => i.Price * i.Qty);

            var normalSubtotal = subtotal - reducedSubtotal;
            return (reducedSubtotal * _reducedRate) + _basePolicy.Calculate(normalSubtotal, ctx);
        }
    }
}
