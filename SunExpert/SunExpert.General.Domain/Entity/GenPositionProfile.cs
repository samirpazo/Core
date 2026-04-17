using System;

namespace SunExpert.General.Domain
{
    public partial class GenPositionProfile
    {
        public int PprID { get; set; }
        public int PstID { get; set; }
        public int TypeProfile { get; set; }
        public string PprDescription { get; set; }
        public byte? PprMinMax { get; set; }
        public Nullable<byte> PprQualificationValue { get; set; }
        public string PprQualificationDescription { get; set; }
        public byte SecStatus { get; set; }
        public byte? PprStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPosition GenPosition { get; set; }
    }
}
