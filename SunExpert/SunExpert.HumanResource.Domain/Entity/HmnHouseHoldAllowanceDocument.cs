using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnHouseholdAllowanceDocument
    {
        public int HdcID { get; set; }
        public Nullable<int> HadID { get; set; }
        public string HdcLocation { get; set; }
        public Nullable<System.DateTime> HdcDate { get; set; }
        public string HdcObservation { get; set; }
        public Nullable<byte> SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnHouseholdAllowanceDetail HmnHouseholdAllowanceDetail { get; set; }
    }
}
