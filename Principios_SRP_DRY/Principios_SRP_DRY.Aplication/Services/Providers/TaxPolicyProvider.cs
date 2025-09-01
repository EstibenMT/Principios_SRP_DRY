using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Principios_SRP_DRY.Aplication.Interfaces.IProviders.Principios_SRP_DRY.Aplication.Interfaces;
using Principios_SRP_DRY.Aplication.Interfaces.IRepository;
using Principios_SRP_DRY.Domain.Entities;
using Principios_SRP_DRY.Domain.Interfaces;
using Principios_SRP_DRY.Domain.Services.Policies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Services.Providers
{
    public sealed class TaxPolicyProvider : ITaxPolicyProvider
    {
        private readonly ITaxSettingsRepository _repo;
        private readonly IMemoryCache _cache;
        private readonly TaxOptions _opt;

        public TaxPolicyProvider(ITaxSettingsRepository repo, IMemoryCache cache, IOptions<TaxOptions> opt)
            => (_repo, _cache, _opt) = (repo, cache, opt.Value);

        public async Task<ITaxPolicy> BuildAsync(string countryCode, DateTime at, IEnumerable<string> categories)
        {
            var key = $"tax:{countryCode}:{at:yyyyMM}:{string.Join(",", categories.OrderBy(c => c).Distinct())}";
            if (_cache.TryGetValue(key, out ITaxPolicy? cached)) return cached!;

            // 1) Base: tasa estándar (BD o default)
            var standardRate = await _repo.GetStandardRateAsync(countryCode, at)
                               ?? _opt.DefaultStandardRate;
            ITaxPolicy policy = new StandardRatePolicy(standardRate);

            // 2) Tasa reducida por categoría (si existe)
            foreach (var cat in categories.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var reduced = await _repo.GetReducedRateAsync(countryCode, cat, at)
                              ?? (_opt.DefaultReducedRatesByCategory.TryGetValue(cat, out var def) ? def : (decimal?)null);

                if (reduced is not null)
                    policy = new ReducedCategoryPolicy(cat, reduced.Value, policy);
            }

            // 3) (Opcional) encadenar más políticas (recargos, exenciones por fecha, etc.)

            _cache.Set(key, policy, TimeSpan.FromHours(1));
            return policy;
        }
    }
}
