using System;

namespace SunExpert.FreshProduction.Domain.Entity
{
    public class PrfIncidenceContainer
    {

        public int IncID { get; set; }
        public byte? TypeInc { get; set; }
        public string IncDescription { get; set; }
        public int SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int CntID { get; set; }
    }
}
