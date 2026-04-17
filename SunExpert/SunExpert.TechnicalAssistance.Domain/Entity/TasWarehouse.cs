using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasWarehouse
    {
        public int WrhID { get; set; }
        public string ArtID { get; set; }
        public int WrhStock { get; set; }
        public string WrhNumberRequirement { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
