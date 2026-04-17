using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicAccessoryAssignmentHistory
    {
        public int AahcID { get; set; }
        public int EayID { get; set; }
        public int CgeID { get; set; }
        public int? EanID { get; set; }
        public int? EadID { get; set; }
        public int? EayStatus { get; set; } //Estado Devolución
        public string AahObservation { get; set; }
        public DateTime? DateDevolution { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
