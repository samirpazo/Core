using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnBusTurnAssign
    {
        public int BtaID { get; set; }
        public int TrnID { get; set; }
        public int PrsID { get; set; }
        public byte BtaJourneyType { get; set; }
        public DateTime BtaStartDate { get; set; }
        public DateTime? BtaEndDate { get; set; }
        public int? StpIDDefault { get; set; }
        public int? StpIDAlternate { get; set; }
        public string BtaObservation { get; set; }
        public bool BtaAttendance { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
