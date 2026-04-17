using System;

namespace SunExpert.General.Domain
{
    public partial class GenPositionWorkingCondition
    {
        public int PwcID { get; set; }
        public int PstID { get; set; }
        public byte TypeWorkingCondition { get; set; }
        public string PwcDescription { get; set; }
        public byte SecStatus { get; set; }
        public byte PwcStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual GenPosition GenPosition { get; set; }
    }
}
