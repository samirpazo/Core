using System;

namespace SunExpert.General.Domain
{
    public partial class GenPositionBackground
    {
        public int PbgID { get; set; }
        public int PstID { get; set; }
        public byte TypeBackground { get; set; }
        public string PbgDescription { get; set; }
        public decimal PbgPercentage { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPosition GenPosition { get; set; }
    }
}
