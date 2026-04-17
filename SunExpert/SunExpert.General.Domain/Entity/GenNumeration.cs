using System;

namespace SunExpert.General.Domain
{
    public partial class GenNumeration
    {
        public int NumID { get; set; }
        public string NumTable { get; set; }
        public int NumCorrelative { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
