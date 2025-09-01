using Principios_SRP_DRY.Domain.Services;

namespace Principios_SRP_DRY.Domain.Interfaces
{
    public interface ITaxPolicy
    {
        decimal Calculate(decimal subtotal, TaxContext ctx);
    }
}
