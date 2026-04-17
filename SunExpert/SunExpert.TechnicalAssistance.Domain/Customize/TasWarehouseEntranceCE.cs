using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasWarehouseEntranceCE
    {
        public int WreID { get; set; }
        public string WreNumberRequirement { get; set; }
        public string WreReason { get; set; }
        public DateTime WreDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
