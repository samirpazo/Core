using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingSealersBagCE
    {
        public int? PsbID { get; set; }
        public string PsbDescription { get; set; }
        public int? PsbStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdate { get; set; }
        public int PloID { get; set; }
        public string PloDescription { get; set; }
    }
}
