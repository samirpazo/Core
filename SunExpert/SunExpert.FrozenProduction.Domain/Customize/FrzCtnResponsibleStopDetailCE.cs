using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnResponsibleStopDetailCE
    {
        public int RsdID { get; set; }
        public int CrpID { get; set; }
        public string RsdReason { get; set; }

        public int NumberMotivos { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
