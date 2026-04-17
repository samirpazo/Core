using System;
using System.Collections.Generic;
using SunExpert.General.Domain;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnPostulation
    {
        public HmnPostulation()
        {
            this.HmnPostulationPosition = new HashSet<HmnPostulationPosition>();
            this.HmnPostulationSelection = new HashSet<HmnPostulationSelection>();
        }
        public int PosID { get; set; }
        public int NtpID { get; set; }
        public Nullable<int> WkrID { get; set; }
        public int CmpID { get; set; }
        public System.DateTime PosDate { get; set; }
        public Nullable<int> MevID { get; set; }
        public int UsrID { get; set; }
        public byte PosSelectedQuantity { get; set; }
        public Nullable<int> SreID { get; set; }
        public Nullable<int> PseID { get; set; }
        public byte TypeEducationLevel { get; set; }
        public byte PosStatus { get; set; }
        public byte SecStatus { get; set; }
        public virtual GenCampaign GenCampaign { get; set; }
        //public virtual SecUser SecUser { get; set; }
        //public virtual OchMedicalEvaluation OchMedicalEvaluation { get; set; }
        public virtual ICollection<HmnPostulationPosition> HmnPostulationPosition { get; set; }
        public virtual ICollection<HmnPostulationSelection> HmnPostulationSelection { get; set; }
    }
}
