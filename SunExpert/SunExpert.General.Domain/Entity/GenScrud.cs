using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenScrud
    {
        public int SrdID { get; set; }
        public string SrdNameScrud { get; set; }
        public string SrdOriginalArrangement { get; set; }
        public string SrdCustomArrangement { get; set; }
        public string SrdCustomModel { get; set; }
        public byte SrdIsAdmin { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
