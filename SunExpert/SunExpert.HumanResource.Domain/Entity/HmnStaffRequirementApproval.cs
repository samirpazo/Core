using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnStaffRequirementApproval
    {
        public int SraID { get; set; }
        public int SreID { get; set; }
        public byte SraOrder { get; set; }
        public int LvaID { get; set; }
        public Nullable<int> UsrID { get; set; }
        public Nullable<int> PstID { get; set; }
        public byte SraStatus { get; set; }
        public Nullable<System.DateTime> SraDate { get; set; }
        public string SraObservation { get; set; }
        public byte SecStatus { get; set; }
        public virtual HmnStaffRequirement HmnStaffRequirement { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
