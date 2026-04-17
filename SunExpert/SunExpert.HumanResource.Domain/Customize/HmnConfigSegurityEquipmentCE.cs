using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnConfigSegurityEquipmentCE
    {
        public int CseID { get; set; }
        public string ArtCode { get; set; }
        public string ArtName { get; set; }
        public int? PstID { get; set; }
        public string PstName { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? SecStatus { get; set; }
        public byte? CseStatus { get; set; }

    }
}
