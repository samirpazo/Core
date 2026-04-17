using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnHouseholdAllowance
    {
        public HmnHouseholdAllowance()
        {
            this.HmnHouseholdAllowanceDetail = new HashSet<HmnHouseholdAllowanceDetail>();
        }
        public int HacID { get; set; }
        public int WkrID { get; set; }
        public System.DateTime HacRegisterDate { get; set; }
        public Nullable<System.DateTime> HacPayDate { get; set; }
        public byte HacChildrenQuantity { get; set; }
        public string HacObservation { get; set; }
        public Nullable<byte> HacException { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual ICollection<HmnHouseholdAllowanceDetail> HmnHouseholdAllowanceDetail { get; set; }
    }
}
