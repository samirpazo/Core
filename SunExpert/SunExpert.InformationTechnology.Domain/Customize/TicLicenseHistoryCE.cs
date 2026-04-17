using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicLicenseHistoryCE
    {
        public int TlhID { get; set; }
        public int TelID { get; set; }
        public int CgeID { get; set; }
        public DateTime? EndDate { get; set; }
        public byte Status { get; set; }
        public int TelLicence { get; set; }
        public string TelSerial { get; set;}
        public string TelEmail { get; set;}
        public int? TelQuantityUsers { get; set;}
        public DateTime? TelExpirationDate { get; set;}
        public string TelLicenceName { get; set;}
        public string TelEditionName { get; set;}
        public int? TelAcquisition { get; set;}
        public string TelAcquisitionName { get; set;}
        public int? TelCycle { get; set;}
        public string TelCycleName { get; set;}

        public string CgeSerie { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string CgeBrandName { get; set; }
        public string CgeModelName { get; set; }
        public string CgeStatusName { get; set; }
        public DateTime SecCreate { get; set; }
        public byte SecStatus { get; set; }
    }
}
