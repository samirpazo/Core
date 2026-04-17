using System;

namespace SunExpert.General.Domain
{
    public partial class GenCampaign
    {
        public GenCampaign()
        {
        }

        public int CmpID { get; set; }
        public string CmpName { get; set; }
        public System.DateTime CmpBeginDate { get; set; }
        public System.DateTime CmpEndDate { get; set; }
        public byte TypeCampaign { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
