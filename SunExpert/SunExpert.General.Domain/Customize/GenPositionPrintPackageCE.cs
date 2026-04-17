using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain.Customize
{
    public class GenPositionPrintPackageCE
    {
        public GenPositionCE Structure { get; set; }
        public GenPositionPrintRequirementCE Requirement { get; set; }
        public List<GenPositionPrintApprovalCE> Approvals { get; set; }
        public GenPositionProfileAllCE Profile { get; set; }
        public GenPositionCE Description { get; set; }
        public GenPositionPrintPerfCE Perf { get; set; }

        public GenPositionPrintPackageCE()
        {
            Structure = new GenPositionCE();
            Requirement = new GenPositionPrintRequirementCE();
            Approvals = new List<GenPositionPrintApprovalCE>();
            Profile = new GenPositionProfileAllCE();
            Description = new GenPositionCE();
            Perf = new GenPositionPrintPerfCE();
        }
    }

    public class GenPositionPrintRequirementCE
    {
        public DateTime? SecCreate { get; set; }
        public int? ReqQuantity { get; set; }
        public string AreName { get; set; }
        public string CceName { get; set; }
        public string PstName { get; set; }
        public string TypeMotiveRequirementName { get; set; }
        public DateTime? ReqEndContract { get; set; }
        public string PstParentName { get; set; }
        public string ReqEstBudget { get; set; }
        public string TypeLaborRegimeName { get; set; }
        public string CmpName { get; set; }
    }

    public class GenPositionPrintApprovalCE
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
    }

    public class GenPositionPrintPerfCE
    {
        public string PrintType { get; set; }
        public long TotalMs { get; set; }
    }
}
