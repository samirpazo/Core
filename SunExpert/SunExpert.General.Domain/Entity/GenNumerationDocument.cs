using System;

namespace SunExpert.General.Domain
{
    public partial class GenNumerationDocument
    {
        public int NudID { get; set; }
        public byte TypeDocument { get; set; }
        public string NudSerie { get; set; }
        public int NudCorrelative { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
