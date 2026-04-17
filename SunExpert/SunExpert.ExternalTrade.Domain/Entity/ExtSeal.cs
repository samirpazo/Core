using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtSeal
    {
        public int SalID { get; set; }
        public string SalNumber { get; set; }
        public byte TypeColor { get; set; }
        public byte TypeSeal { get; set; }
        public byte? SalStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}