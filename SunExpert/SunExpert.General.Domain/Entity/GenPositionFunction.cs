using System;

namespace SunExpert.General.Domain
{
    public partial class GenPositionFunction
    {
        public int PfnID { get; set; }
        public int PstID { get; set; }
        public string PfnDescription { get; set; }
        public Nullable<byte> PfnIsPrimary { get; set; }
        public byte SecStatus { get; set; }
        public byte PfnStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPosition GenPosition { get; set; }
    }
}
