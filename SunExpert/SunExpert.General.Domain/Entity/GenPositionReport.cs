using System;

namespace SunExpert.General.Domain
{
    public partial class GenPositionReport
    {
        public int RppID { get; set; }
        public string RppDescription { get; set; }
        public Nullable<int> PstID { get; set; }
        public string RppUsers { get; set; }
        public byte RppFrequency { get; set; }
        public byte SecStatus { get; set; }
        public byte RppStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPosition GenPosition { get; set; }
    }
}
