using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Aplication.Dto.RequestDto
{
    public class UpdateOrderEmailDto
    {
        public int OrderId { get; set; }
        public string NewEmail { get; set; } = string.Empty;
    }
}
