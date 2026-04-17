using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicLicenceAvailableCE
    {
        public int TelID { get; set; }
        public int TelQuantityUsers { get; set; }
        public DateTime? TelExpirationDate { get; set; }
        public string TelLicenceName { get; set; }
        public string TelEditionName { get; set; }
        public string TelEmail { get; set; }
        public string TelSerial { get; set; }
        public byte SecStatus { get; set; }
        public int DevicesConnected { get; set; }

    }
}
