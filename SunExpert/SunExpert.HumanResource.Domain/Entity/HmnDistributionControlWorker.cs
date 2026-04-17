using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnDistributionControlWorker
    {
        public int DcwID { get; set; }
        public int DscID { get; set; }
        public int WkrID { get; set; }
        public DateTime? DcwEndDate { get; set; }        
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
