using System;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsRequirementDetailReleasedCE
    {
        public int RdrID { get; set; }
        public int ReqID { get; set; }
        public int DerID { get; set; }
        public int RdrQuantity { get; set; }
        public DateTime RdrDate { get; set; }
        public byte RdrStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
