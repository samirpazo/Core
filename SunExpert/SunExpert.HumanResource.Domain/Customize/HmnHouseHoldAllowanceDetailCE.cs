using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnHouseHoldAllowanceDetailCE
    {
        public int HadID { get; set; }
        public int HacID { get; set; }
        public int NtpID { get; set; }
        public byte TypeRelation { get; set; }
        public byte HadHaveDocument { get; set; }
        public string HadObservation { get; set; }
        public byte HadException { get; set; }
        public System.DateTime HadApprovalDate { get; set; }
        public string HadObservationApproval { get; set; }
        public byte HadStatus { get; set; }
        public Nullable<System.DateTime> HadRegisterDate { get; set; }
        public string NtpFullName { get; set; }
        public string TypeSexText { get; set; }
        public byte TypeSex { get; set; }
        public int NtpYear { get; set; }
        public string TypeRelationText { get; set; }
        public string HadStatusText { get; set; }
        public string PrsDocumentNumber { get; set; }


    }
}
