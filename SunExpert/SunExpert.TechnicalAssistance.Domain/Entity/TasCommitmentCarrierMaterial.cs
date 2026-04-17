using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasCommitmentCarrierMaterial
    {
        //[Key]
        public int CcmID { get; set; }
        public int DrvID { get; set; }
        public string ArtID { get; set; }
        public int CcmCount { get; set; }
        public int CcmCampaignNumber { get; set; }
        public byte CcmStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
