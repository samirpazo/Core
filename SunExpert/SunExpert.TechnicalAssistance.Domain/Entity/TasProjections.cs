using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasProjections
    {
        public int PjtID { get; set; }
        public int FltID { get; set; }
        public int PdsID { get; set; }
        public int CmpID { get; set; }
        public int NtpSuperviceID { get; set; }
        public int PjtQuantity { get; set; }
        public byte PjtStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
