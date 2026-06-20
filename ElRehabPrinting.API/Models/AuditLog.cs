using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class AuditLog
    {
        public long Id { get; set; }
        public int? Actor_User_Id { get; set; }
        public string Actor_Role { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Entity_Type { get; set; } = string.Empty;
        public int Entity_Id { get; set; }
        public string Old_Value { get; set; } = string.Empty;
        public string New_Value { get; set; } = string.Empty;
        public string Ip_Address { get; set; } = string.Empty;
        public DateTime Created_At { get; set; }
        public User Actor { get; set; }

    }
}
