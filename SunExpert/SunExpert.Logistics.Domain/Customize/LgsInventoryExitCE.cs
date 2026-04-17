using System;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsInventoryExitCE
    {
        public int IexID { get; set; }
        public DateTime IexDate { get; set; }
        public string PrsDocumentNumberOutput { set; get; }
        public string IexCodeExternal { get; set; }
        public string IexCommentary { get; set; }
        public string IexGloss { get; set; }
        public byte? IexStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
