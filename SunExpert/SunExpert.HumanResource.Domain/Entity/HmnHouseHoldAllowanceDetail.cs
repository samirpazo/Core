using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnHouseholdAllowanceDetail
    {
        public HmnHouseholdAllowanceDetail()
        {
            this.HmnHouseholdAllowanceDocument = new HashSet<HmnHouseholdAllowanceDocument>();
        }

        public int HadID { get; set; }
        public int HacID { get; set; }
        public Nullable<int> NtpID { get; set; }
        public byte TypeRelation { get; set; }
        public System.DateTime HadRegisterDate { get; set; }
        public byte HadHaveDocument { get; set; }
        public string HadObservation { get; set; }
        public byte HadException { get; set; }
        public Nullable<System.DateTime> HadApprovalDate { get; set; }
        public string HadObservationApproval { get; set; }
        public Nullable<int> UsrApprovalID { get; set; }
        public byte HadStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public Nullable<System.DateTime> SecDate { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnHouseholdAllowance HmnHouseholdAllowance { get; set; }
        public virtual ICollection<HmnHouseholdAllowanceDocument> HmnHouseholdAllowanceDocument { get; set; }
    }
}
