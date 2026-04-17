using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnProcessContainersCE
    {
        public int FpcID { get; set; }
        public string FpcDescription { get; set; }
        public int? FpcCapacity { get; set; }
        public int? FcpCapacityTon { get; set; }
        public int? FpcStatus { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime? SecUpdate { get; set; }

        public int? TypeProcessContainers { get; set; }

        public string TypeProcessContainersDescription { get; set; }
        public int? inCarUsage { get; set; }
        public int? FpcArea { get; set; }
        public string FpcAreaName { get; set; }
        public decimal? FtmWeigthNet { get; set; }
    }
}
