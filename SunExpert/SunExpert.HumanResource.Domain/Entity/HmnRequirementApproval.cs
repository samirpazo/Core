using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnRequirementApproval
    {
        public int RapID { get; set; }
        public int ReqID { get; set; }
        public byte RapApprovalOrd { get; set; }
        public int ApprovalPstID { get; set; }
        public int? ApprovalNtpID { get; set; }
        public DateTime? RapApprovalDT { get; set; }
        public byte RapStatus { get; set; }
        public string RapObservation { get; set; }
        public string ReqEstBudget { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
    }
}
