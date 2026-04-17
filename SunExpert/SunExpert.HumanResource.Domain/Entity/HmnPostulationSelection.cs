using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnPostulationSelection
    {
        public int PseID { get; set; }
        public int PosID { get; set; }
        public int SreID { get; set; }
        public System.DateTime PseSelectionDate { get; set; }
        public int UsrSelectionID { get; set; }
        public Nullable<System.DateTime> PseDeselectionDate { get; set; }
        public Nullable<int> UsrDeselectionID { get; set; }
        public byte SecStatus { get; set; }

        public virtual HmnPostulation HmnPostulation { get; set; }
        public virtual HmnStaffRequirement HmnStaffRequirement { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
