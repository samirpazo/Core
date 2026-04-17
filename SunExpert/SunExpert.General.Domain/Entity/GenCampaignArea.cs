using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenCampaignArea
    {
        public int CmaID { get; set; }
        public int AreID { get; set; }
        public byte TypeArea { get; set; }
        public byte TypeCultive { get; set; }
        public DateTime CmaBeginDate { get; set; }
        public DateTime CmaEndDate { get; set; }
        public byte CmaStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
