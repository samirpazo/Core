using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MenuTypeWorkerCE
    {
        public int MnwID { get; set; }
        public int WkrID { get; set; }
        public int MntID { get; set; }
        public DateTime MnwValidityInit { get; set; }
        public DateTime? MnwValidityEnd { get; set; }
        public string MnwReason { get; set; }
        public string MenuTypeText { get; set; }
        public byte? MnwEndIsIndeterminate { get; set; }
        public string PrsFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte MnwStatus { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte? MnwIsFree { get; set; }
    }
}
