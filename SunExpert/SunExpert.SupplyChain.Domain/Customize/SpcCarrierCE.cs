using System;

namespace SunExpert.SupplyChain.Domain.Entity
{
    public class SpcCarrierCE
    {
        public int SpcID { get; set; }
        public string SpcDocument { get; set; }
        public string SpcCompanyName { get; set; }
        public string SpcCommercialName { get; set; }
        public string SpcDirection { get; set; }
        public int? CountDocuments { get; set; }



        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
