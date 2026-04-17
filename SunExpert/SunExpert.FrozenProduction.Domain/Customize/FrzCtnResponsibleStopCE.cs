using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnResponsibleStopCE
    {
        public int CrpID { get; set; }
        public string CrpDescription { get; set; }
        public byte CrpState { get; set; }

        public int NumberMotivos { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual List<FrzCtnResponsibleStop> FrzCtnResponsibleStopDetail { get; set; }
    }
}
