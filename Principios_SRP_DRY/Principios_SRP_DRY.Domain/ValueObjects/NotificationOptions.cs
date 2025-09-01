using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.ValueObjects
{
    public sealed class NotificationOptions
    {
        public string FromAddress { get; set; } = "";
        public string AdminEmail { get; set; } = "";
    }
}
