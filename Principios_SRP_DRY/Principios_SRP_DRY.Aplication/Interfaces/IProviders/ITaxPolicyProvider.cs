using Principios_SRP_DRY.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Interfaces.IProviders
{
    namespace Principios_SRP_DRY.Aplication.Interfaces
    {
        public interface ITaxPolicyProvider
        {
            Task<ITaxPolicy> BuildAsync(string countryCode, DateTime at, IEnumerable<string> categories);
        }
    }
}
