using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenPositionFunctionRecord
    {
        public int PsrID { get; set; }
        public int PstID { get; set; }
        public int PfnID { get; set; }
        public string PfnDescription { get; set; }
        public byte PsrStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public string Comment { get; set; }
    }
}
