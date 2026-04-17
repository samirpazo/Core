using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenCampaignAreaCE
    {
        public int CmaID { get; set; }
        public int AreID { get; set; }
        public string CmaName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeArea { get; set; }
        public string TypeAreaName { get; set; }
        public DateTime CmaBeginDate { get; set; }
        public DateTime CmaEndDate { get; set; }
        public byte? CmaStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
