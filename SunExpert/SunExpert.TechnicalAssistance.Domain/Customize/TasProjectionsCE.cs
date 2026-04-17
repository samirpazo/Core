using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasProjectionsCE
    {
        public int PjtID { get; set; }
        public int? FltID { get; set; }
        public int? PdsID { get; set; }
        public int? CmpID { get; set; }
        public int? NtpSuperviceID { get; set; }
        public int? PjtQuantity { get; set; }
        public byte? PjtStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string FltName { get; set; }
        public string FagName { get; set; }
        public string PrdCardName { get; set; }
        public string PdsName { get; set; }
        public decimal FltHectares { get; set; }
        public string CmpName { get; set; }
        public string Supervice { get; set; }
        public string PjtStatusName { get; set; }
        public string PjtStatusColor { get; set; }
        public int? PdsYear { get; set; }
    }
}
