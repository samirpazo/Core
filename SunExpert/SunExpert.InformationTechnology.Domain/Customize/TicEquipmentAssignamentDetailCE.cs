using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentAssignamentDetailCE
    {
        public int AsdID { get; set; }
        public int AsgID { get; set; }
        public int? CptID { get; set; }
        public byte? TypeComponent { get; set; }
        public string TypeComponentName { get; set; }
        public byte? TypeBrand { get; set; }
        public string TypeBrandName { get; set; }
        public string CptModel { get; set; }
        public string CptSerie { get; set; }
        public int? LcsID { get; set; }
        public DateTime? AsgDateAssignament { get; set; }
        public DateTime? AsgDateReturn { get; set; }
        public byte AsdSatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public string NtpFullName { get; set; }
        public string NtpPositionName { get; set; }
        public string NtpAreaName { get; set; }

        //public virtual TicEquipmentAssignamentCE TicEquipmentAssignament { get; set; }
    }
}
