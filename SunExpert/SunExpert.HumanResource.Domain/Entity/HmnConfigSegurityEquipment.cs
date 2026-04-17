using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnConfigSegurityEquipment
    {
        public int CseID { get; set; }
        public string ArtCode { get; set; }
        public int? PstID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? SecStatus { get; set; }
        public string ArtName { get; set; }
        public byte? CseStatus { get; set; }

    }
}
