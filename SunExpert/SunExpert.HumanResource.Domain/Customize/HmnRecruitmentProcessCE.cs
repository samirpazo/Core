using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnRecruitmentProcessCE
    {
        public int RprID { get; set; }
        public int ReqID { get; set; }
        public byte RprStatus { get; set; }
        public int? PstResponsibleID { get; set; }
        public int? ParentRprID { get; set; }
        public DateTime? AllowReopenUntil { get; set; }
        public string TemplateJSON { get; set; }
        public int? RprCloseDate { get; set; }
        public int UsrCreateID { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string ReqEstBudget { get; set; }

        // Customized fields
        public string ReqName { get; set; }
        public int CmpID { get; set; }
        public string CmpName { get; set; }
        public string AreName { get; set; }
        public byte TypeRequirement { get; set; }
        public string TypeRequirementName { get; set; }
        public int ReqQuantity { get; set; }
        public string ReqStatusName { get; set; }
        public string RequestedPosition { get; set; }
        public string RprStatusName { get; set; }
        public string PstResponsibleName { get; set; }
        public string UsrCreateName { get; set; }
        public string UsrUpdateName { get; set; }

        // Counters
        public int TotalCandidates { get; set; }
        public int SelectedCount { get; set; }
        public int RejectedCount { get; set; }
    }
}
