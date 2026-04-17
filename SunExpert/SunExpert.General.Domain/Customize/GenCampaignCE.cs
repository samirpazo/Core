using System;

namespace SunExpert.General.Domain
{
    public class GenCampaignCE
    {
        public int CmpID { get; set; }
        public string CmpName { get; set; }
        public DateTime CmpBeginDate { get; set; }
        public DateTime CmpEndDate { get; set; }
        public byte TypeCampaign { get; set; }
        public string TypeCampaignText { get; set; }
        public byte SecStatus { get; set; }
        public byte MntStatus { get; set; }
    }
}
