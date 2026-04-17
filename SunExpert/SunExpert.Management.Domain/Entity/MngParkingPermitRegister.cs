using System;

namespace SunExpert.Management.Domain.Entity
{
    public class MngParkingPermitRegister
    {
        public int PprID { get; set; }
        public int PkpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? DateIncome { get; set; }
        public DateTime? DateExitLunch { get; set; }
        public DateTime? DateIncomeLunch { get; set; }
        public DateTime? DateExit { get; set; }
        public byte PprStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public int TypeImcome { get; set; }
        public string LicensePlate { get; set; }
    }
}
