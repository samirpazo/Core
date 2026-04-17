using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public partial class GenPosition
    {
        public GenPosition()
        {
            //this.GenLevelApprovalPosition = new HashSet<GenLevelApprovalPosition>();
            this.GenPositionReport = new HashSet<GenPositionReport>();
            this.GenPositionBackground = new HashSet<GenPositionBackground>();
            this.GenPositionFunction = new HashSet<GenPositionFunction>();
            this.GenPositionProfile = new HashSet<GenPositionProfile>();
            this.GenPositionWorkingCondition = new HashSet<GenPositionWorkingCondition>();
            //this.HmnOrganizationLevel = new HashSet<HmnOrganizationLevel>();
            //this.HmnStaffRequirement = new HashSet<HmnStaffRequirement>();
        }

        public int PstID { get; set; }
        public string PstName { get; set; }
        public string LbrID { get; set; }
        public string PstAbbreviation { get; set; }
        public Nullable<byte> TypePosition { get; set; }
        public Nullable<int> PstCodeSunat { get; set; }
        public int? PstScireID { get; set; }
        public string PstObjective { get; set; }
        public Nullable<byte> PstIsBascCritic { get; set; }
        public Nullable<byte> PstIsBascCriticSST { get; set; }
        public Nullable<byte> TypeOrgLevel { get; set; }
        public Nullable<byte> PstFunctionalGroup { get; set; }
        public Nullable<int> AreID { get; set; }
        public Nullable<byte> PstDeparment { get; set; }
        public Nullable<byte> PstIsPermanent { get; set; }
        public Nullable<byte> PstMedical { get; set; }
        public Nullable<byte> PstStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        //public virtual ICollection<GenLevelApprovalPosition> GenLevelApprovalPosition { get; set; }
        public virtual ICollection<GenPositionReport> GenPositionReport { get; set; }
        public virtual ICollection<GenPositionBackground> GenPositionBackground { get; set; }
        public virtual ICollection<GenPositionFunction> GenPositionFunction { get; set; }
        public virtual ICollection<GenPositionProfile> GenPositionProfile { get; set; }
        public virtual ICollection<GenPositionWorkingCondition> GenPositionWorkingCondition { get; set; }
        //public virtual ICollection<HmnOrganizationLevel> HmnOrganizationLevel { get; set; }
        //public virtual ICollection<HmnStaffRequirement> HmnStaffRequirement { get; set; }
        public int? PstParentID { get; set; }
        public int HlvID { get; set; }
        public int OgrID { get; set; }
        public bool PstIsConfidence { get; set; } = false;
        public bool PstIsAuditable { get; set; } = true;
    }
}
