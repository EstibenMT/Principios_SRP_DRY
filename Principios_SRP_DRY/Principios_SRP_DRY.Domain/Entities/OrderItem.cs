using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public class OrderItem
    {
        public string ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        public OrderItem(string productId, int qty, decimal price)
        {
            ProductId = productId;
            Quantity = qty;
            Price = price;
        }
    }
}
