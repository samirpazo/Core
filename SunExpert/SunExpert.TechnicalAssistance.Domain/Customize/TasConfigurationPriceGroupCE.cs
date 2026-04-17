using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasConfigurationPriceGroupCE
    {
        public int CpgID { get; set; }
        public DateTime CpgDateBegin { get; set; }
        public DateTime CpgDateEnd { get; set; }
        public decimal CpgAmount { get; set; }
        public decimal? CpgAmountDiscard { get; set; }
        public string CpgStatusName { get; set; }
        public string CpgStatusColor { get; set; }
        public byte CpgStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string CertificationsName { get; set; }

        public byte? TypeCurrency { get; set; }

        public virtual List<TasConfigurationPriceGroupDetailCE> TasConfigurationPriceGroupDetails { get; set; }
    }
}
