using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicLicenseHistory
    {
        public int TlhID { get; set; }
        public int TelID { get; set; }
        public int CgeID { get; set; }
        public DateTime? EndDate { get; set; }
        public byte Status { get; set; }
        public int UsrCreateID { get; set; }
        //public byte SecStatus { get; set; }
    }
}
