using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Dto.RequestDto
{
    public class ApplyCouponRequestDto
    {
        public string Code { get; set; } = default!;
        public string Email { get; set; } = default!;
        public List<OrderItemDto> Items { get; set; } = new();
    }

}
