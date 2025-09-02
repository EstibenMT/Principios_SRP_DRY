using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.Entities
{
    public class CouponLog
    {
        public int Id { get; private set; }
        public string Code { get; private set; }
        public string Email { get; private set; }
        public DateTime AppliedAt { get; private set; }
        public decimal Subtotal { get; private set; }
        public decimal Discounted { get; private set; }

        public CouponLog(string code, string email, DateTime appliedAt, decimal subtotal, decimal discounted)
        {
            Code = code ?? throw new ArgumentNullException(nameof(code));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            AppliedAt = appliedAt;
            Subtotal = subtotal;
            Discounted = discounted;
        }
    }
}
