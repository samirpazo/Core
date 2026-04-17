using System;

namespace SunExpert.Security.Domain
{
    public class SecApprovalCircuit
    {
        public int AccID { get; set; }
        public int AreID { get; set; }
        public DateTime AccBeginDate { get; set; }
        public DateTime AccEndDate { get; set; }
        public string AccName { get; set; }
        public byte TypeCircuit { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
