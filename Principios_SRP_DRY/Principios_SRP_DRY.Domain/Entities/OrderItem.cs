using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public class OrderItem
    {
        public int ProductId { get; }
        public string Category { get; }
        public int Quantity { get; }
        public decimal Price { get; }

        public OrderItem(int productId, string category, int quantity, decimal price)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be > 0");
            if (price < 0) throw new ArgumentException("Price must be >= 0");

            ProductId = productId;
            Category = category ?? throw new ArgumentNullException(nameof(category));
            Quantity = quantity;
            Price = price;
        }
    }
}
