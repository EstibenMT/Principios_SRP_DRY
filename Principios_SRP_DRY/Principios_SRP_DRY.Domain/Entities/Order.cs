using Principios_SRP_DRY.Domain.Interfaces;
using Principios_SRP_DRY.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public class Order
    {
        private readonly ITaxPolicy? _taxPolicy;
        public int Id { get; private set; }
        public string CustomerEmail { get; private set; }
        public string CountryCode { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public List<OrderItem> Items { get; private set; }
        public decimal Tax { get; private set; }
        public decimal Subtotal => Items.Sum(i => i.Price * i.Quantity);        
        public decimal Total => Subtotal + Tax;

        public Order(string customerEmail, string countryCode, List<OrderItem> items, ITaxPolicy taxPolicy)
        {
            CustomerEmail = customerEmail ?? throw new ArgumentNullException(nameof(customerEmail));
            CountryCode = countryCode ?? throw new ArgumentNullException(nameof(countryCode));
            Items = items ?? throw new ArgumentNullException(nameof(items));
            if (!items.Any()) throw new ArgumentException("Order must have items");
            CreatedAt = DateTime.UtcNow;
            _taxPolicy = taxPolicy ?? throw new ArgumentNullException(nameof(taxPolicy));
            Tax = TaxCalculate();
        }

        public Order(string customerEmail, string countryCode, List<OrderItem> items, decimal tax)
        {
            CustomerEmail = customerEmail ?? throw new ArgumentNullException(nameof(customerEmail));
            CountryCode = countryCode ?? throw new ArgumentNullException(nameof(countryCode));
            Items = items ?? throw new ArgumentNullException(nameof(items));
            if (!items.Any()) throw new ArgumentException("Order must have items");
            CreatedAt = DateTime.UtcNow;
            Tax = tax;
        }

        private decimal TaxCalculate()
            => _taxPolicy!.Calculate(Subtotal, BuildTaxContext());

        public void UpdateEmail(string newEmail)
        {
            if (string.IsNullOrWhiteSpace(newEmail)) throw new ArgumentException("Email required");
            CustomerEmail = newEmail;
        }

        private TaxContext BuildTaxContext()
            => new TaxContext(
                CountryCode,
                CreatedAt,
                Items.Select(i => (i.ProductId, i.Category, i.Price, i.Quantity)).ToArray()
            );
    }
}
