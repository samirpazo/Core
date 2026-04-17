using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasNegotiationCompanies
    {
        public int NcsID { get; set; }
        public int VtpID { get; set; }
        public string NcsName { get; set; }
        public Decimal? NcsPercentage { get; set; }
        public string NcsBenefits { get; set; }
        public byte? SecStatus { get; set; }     // TINYINT
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual TasVisitsToProducers TasVisitsToProducers { get; set; }
    }
}
