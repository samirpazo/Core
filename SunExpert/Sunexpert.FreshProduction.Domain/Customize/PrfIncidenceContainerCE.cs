using System;

namespace SunExpert.FreshProduction.Domain.Customize
{
    public class PrfIncidenceContainerCE
    {
        public int IncID { get; set; }
        public byte? TypeInc { get; set; }
        public string IncDescription { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int CntID { get; set; }
        public string DedDescription { get; set; }
        public string CntDescription { get; set; }
    }
}
