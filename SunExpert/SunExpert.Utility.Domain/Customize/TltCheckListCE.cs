using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltCheckListCE
    {
        public int CktID { get; set; }
        public string CktName { get; set; }
        public int UsrID { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string NtpFullName { get; set; }
    }
}
