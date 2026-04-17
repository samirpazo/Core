using System;

namespace SunExpert.SupplyChain.Domain.Entity
{
    public class SpcCarrier
    {
        public int? SpcID { get; set; }
        public string SpcDocument { get; set; }
        public string SpcCompanyName { get; set; }
        public string SpcCommercialName { get; set; }
        public string SpcDirection { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    
    }
}
