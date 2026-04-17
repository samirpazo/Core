using System;
using System.Collections.Generic;

namespace SunExpert.Security.Domain
{
    public class SecApprovalTransactionCE
    {
        public int? AccID { get; set; }
        public int AtsID { get; set; }
        public byte? TypeApproval { get; set; }
        public DateTime AtsDateTransaction { get; set; }
        public int PstID { get; set; }
        public int? UsrIDTrigger { get; set; }
        public int? UsrCreateID { get; set; }
        public byte? AtsStatus { get; set; }
        public byte SecStatus { get; set; }
        public int DocEntry { get; set; }
        public string DocumentNumber { get; set; }
        public string AtsObservation { get; set; }
        public string UsrName { get; set; }
        public string AreName { get; set; }
        public string TypeApprovalText { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? AtsIDTrigger { get; set; }
        public string AtsAttach1 {  get; set; }


        public List<SecUserCE> UsersApproved { get; set; }
    }
}
