using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditLogger
{
    public class AuditContext
    {
        public string UserId { get; set; }
        public string TableName { get; set; }
        public string OriginIp { get; set; }
    }
}
