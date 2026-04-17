using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnStaffingRequirementCE
    {
        public int ReqID { get; set; }
        public int CmpID { get; set; }
        public int ParentReqID { get; set; }
        public byte TypeRequirement { get; set; }
        public byte TypeMotiveRequirement { get; set; }
        public int AreID { get; set; }
        public int ReqPstID { get; set; }
        public int ReqQuantity { get; set; }
        public string ReqEstBudget { get; set; }
        public byte ReqStatus { get; set; }
        public int CceID { get; set; }
        public DateTime ReqEndContract { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public List<HmnWeeklyProjection> Projections { get; set; } = new List<HmnWeeklyProjection>();

        public string CmpName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string ReqStatusName { get; set; }
        public string UsrCreateName { get; set; }
        public string CceName { get; set; }
        public string PstParentName { get; set; }
        public string TypeRequirementName { get; set; } 
        public string TypeMotiveRequirementName { get; set; }
        public string PstDescription { get; set; }
        public string TypeLaborRegimeName { get; set; }
    }
}