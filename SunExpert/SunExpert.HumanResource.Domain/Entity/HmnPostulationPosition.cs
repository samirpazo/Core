using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnPostulationPosition
    {
        public HmnPostulationPosition()
        {
            this.HmnPostulationProfile = new HashSet<HmnPostulationProfile>();
            this.HmnPostulationWorkingCondition = new HashSet<HmnPostulationWorkingCondition>();
        }

        public int PspID { get; set; }
        public int PosID { get; set; }
        public int PstID { get; set; }
        public byte PspMain { get; set; }
        public byte TypeProfileQualification { get; set; }
        public string PspProfileObservation { get; set; }
        public System.DateTime PspProfileDate { get; set; }
        public int UsrProfileID { get; set; }
        public Nullable<byte> TypeWorkingConditionQualification { get; set; }
        public string PspWorkingConditionObservation { get; set; }
        public Nullable<System.DateTime> PspWorkingConditionDate { get; set; }
        public Nullable<int> UsrWorkingConditionID { get; set; }
        public byte TypeTurn { get; set; }
        public byte PspSelected { get; set; }
        public byte SecStatus { get; set; }

        public virtual HmnPostulation HmnPostulation { get; set; }
        public virtual ICollection<HmnPostulationProfile> HmnPostulationProfile { get; set; }
        //public virtual SecUser SecUser { get; set; }
        public virtual ICollection<HmnPostulationWorkingCondition> HmnPostulationWorkingCondition { get; set; }
    }
}

