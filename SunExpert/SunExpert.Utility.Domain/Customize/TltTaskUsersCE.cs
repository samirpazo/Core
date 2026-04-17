using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltTaskUsersCE
    {
        public int TtuID { get; set; }
        public int TskID { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public string NtpFullName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
