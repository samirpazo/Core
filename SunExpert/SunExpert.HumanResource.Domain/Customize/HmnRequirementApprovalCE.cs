using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnRequirementApprovalCE
    {
        public int RapID { get; set; }
        public int ReqID { get; set; }
        public byte RapApprovalOrd { get; set; }
        public int ApprovalPstID { get; set; }
        public int? ApprovalNtpID { get; set; }
        public DateTime? RapApprovalDT { get; set; }
        public byte RapStatus { get; set; }
        public string RapObservation { get; set; }
        public string PstName { get; set; }
        public string PrsName { get; set; }
        public string RapStatusName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
