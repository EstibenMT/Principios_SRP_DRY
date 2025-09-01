using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SRP_DRY.Domain.ValueObjects
{
    public sealed class EmailMessage
    {
        public string From { get; }
        public string To { get; }
        public string Subject { get; }
        public string Body { get; }

        public EmailMessage(string from, string to, string subject, string body)
        {
            From = from; To = to; Subject = subject; Body = body;
        }
    }
}
