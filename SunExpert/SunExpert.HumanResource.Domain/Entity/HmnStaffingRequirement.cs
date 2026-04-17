using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnStaffingRequirement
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

        //Projections
        public List<HmnWeeklyProjection> Projections { get; set; } = new List<HmnWeeklyProjection>();
    }
}