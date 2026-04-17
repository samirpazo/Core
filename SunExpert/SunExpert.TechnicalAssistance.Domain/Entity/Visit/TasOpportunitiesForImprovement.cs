using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasOpportunitiesForImprovement
    {
        public int OftID { get; set; }
        public int VtpID { get; set; }
        public string OftComment { get; set; }
        public byte? SecStatus { get; set; }     // TINYINT
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual TasVisitsToProducers TasVisitsToProducers { get; set; }
    }
}
