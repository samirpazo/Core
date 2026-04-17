using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Entity
{
    public class TltCheckList
    {
        public int CktID { get; set; }
        public string CktName { get; set; }
        public int UsrID { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
