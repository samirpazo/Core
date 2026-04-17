using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnDistributionControl
    {
        public int DscID { get; set; }
        public DateTime DscBeginDate { get; set; }
        public decimal DscHourQuantity { get; set; }
        public byte SecStatus { get; set; } 
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
