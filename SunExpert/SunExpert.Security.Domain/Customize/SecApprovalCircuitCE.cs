using System;

namespace SunExpert.Security.Domain
{
    public class SecApprovalCircuitCE
    {
        public int AccID { get; set; }
        public int AreID { get; set; }
        public string AreName { get; set; }
        public DateTime AccBeginDate { get; set; }
        public DateTime AccEndDate { get; set; }
        public string AccName { get; set; }
        public byte TypeCircuit { get; set; }
        public string TypeCircuitText { get; set; }
        public string TrsTableName { get; set; }
        public byte SecStatus { get; set; }

        public int PstID { get; set; }
    }
}
