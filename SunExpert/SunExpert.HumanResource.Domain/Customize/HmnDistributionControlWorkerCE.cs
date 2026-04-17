using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain
{
    public class HmnDistributionControlWorkerCE
    {
        public int DcwID { get; set; }
        public int DscID { get; set; }
        public int WkrID { get; set; }
        public DateTime? DcwBeginDate { get; set; }
        public DateTime? DcwEndDate { get; set; }
        public byte SecStatus { get; set; }
        public decimal DscHourQuantity { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string AreName { get; set; }
        
        
    }
}
