using System;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsArticleCategoryCE
    {
        public int ArcID { get; set; }
        public string ArcDescription { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public byte ArcStatus { get; set; }
        public byte SecStatus { get; set; }

        //filters
        public int AreID { get; set; }
    }
}
