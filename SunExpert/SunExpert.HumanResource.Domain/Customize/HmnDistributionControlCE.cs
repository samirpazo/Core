using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain
{
    public class HmnDistributionControlCE
    {
        public int DscID { get; set; }
        public DateTime DscBeginDate { get; set; }
        public decimal DscHourQuantity { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
