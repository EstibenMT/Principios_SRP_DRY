using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public class Order
    {
        public int Id { get; private set; }
        public string CustomerEmail { get; private set; }
        public List<OrderItem> Items { get; private set; }
        public decimal Subtotal => Items.Sum(i => i.Price * i.Quantity);
        public decimal Tax => Subtotal * 0.19m;
        public decimal Total => Subtotal + Tax;

        public Order(string customerEmail, List<OrderItem> items)
        {
            CustomerEmail = customerEmail;
            Items = items;
        }
    }
}
