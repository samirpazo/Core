using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsInventoryExit
    {
        public int IexID { get; set; }
        public DateTime? IexDate { get; set; }
        public int? NtpCollectedID { set; get; }
        public int? NtpDispatchedID { set; get; }
        public string IexPathFile { get; set; }
        public string IexCodeExternal { get; set; }
        public string IexCommentary { get; set; }
        public string IexGloss { get; set; }
        public byte? IexStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual List<LgsInventoryExitDetail> Details { get; set; }
    }
}
