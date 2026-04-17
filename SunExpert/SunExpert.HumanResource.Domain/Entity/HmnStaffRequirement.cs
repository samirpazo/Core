using System;
using System.Collections.Generic;
using SunExpert.General.Domain;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnStaffRequirement
    {
        public HmnStaffRequirement()
        {
            this.HmnPostulationSelection = new HashSet<HmnPostulationSelection>();
            this.HmnStaffRequirementApproval = new HashSet<HmnStaffRequirementApproval>();
            this.HmnStaffRequirementReprogrammed = new HashSet<HmnStaffRequirementReprogrammed>();
        }

        public int SreID { get; set; }
        public byte TypeStaffRequirement { get; set; }
        public byte TypeDocument { get; set; }
        public string SreDocumentNumber { get; set; }
        public Nullable<int> CmpID { get; set; }
        public Nullable<int> SreReferenceID { get; set; }
        public System.DateTime SreDocumentDate { get; set; }
        public int SreRequiredQuantity { get; set; }
        public int PstID { get; set; }
        public System.DateTime SreContractBegin { get; set; }
        public System.DateTime SreContractEnd { get; set; }
        public int AreID { get; set; }
        public Nullable<byte> TypeTurn { get; set; }
        public int CceID { get; set; }
        public Nullable<int> PstSuperiorID { get; set; }
        public Nullable<System.DateTime> SreToSelectionDate { get; set; }
        public int SreSelectedQuantity { get; set; }
        public int SreAttendedQuantity { get; set; }
        public byte SreIsReprogrammed { get; set; }
        public System.DateTime SreAttendedBegin { get; set; }
        public Nullable<System.DateTime> SreAttendedDate { get; set; }
        public System.DateTime SreAttendedEnd { get; set; }
        public byte SreStatus { get; set; }
        public string SreObservation { get; set; }
        public int UsrID { get; set; }
        public int PstUserID { get; set; }
        public byte SecStatus { get; set; }

        public virtual GenCampaign GenCampaign { get; set; }
        public virtual GenPosition GenPosition { get; set; }
        public virtual ICollection<HmnPostulationSelection> HmnPostulationSelection { get; set; }
        //public virtual SecUser SecUser { get; set; }
        public virtual ICollection<HmnStaffRequirementApproval> HmnStaffRequirementApproval { get; set; }
        public virtual ICollection<HmnStaffRequirementReprogrammed> HmnStaffRequirementReprogrammed { get; set; }
    }
}
