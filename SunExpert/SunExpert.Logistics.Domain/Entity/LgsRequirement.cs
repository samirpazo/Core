using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsRequirement
    {
        public int ReqID { get; set; }
        public string ReqDocumentNumber { get; set; }
        public byte? TypeRequirement { get; set; }
        public DateTime? ReqDate { get; set; }
        public int? CmpID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public DateTime? ReqAuthorizationDate { get; set; }
        public DateTime? ReqCancelDate { get; set; }
        public DateTime? ReqAttentionDate { get; set; }
        public byte? ReqCommitted { get; set; }
        public string ReqObservation { get; set; }
        public byte? ReqStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual List<LgsRequirementDetail> Details { get; set; }

    }
}
