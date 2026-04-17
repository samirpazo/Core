using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasConfigurationPriceGroupDetail
    {
        public int CpdID { get; set; }
        public int CpgID { get; set; }
        public int CrtID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }


        public virtual TasConfigurationPriceGroup TasConfigurationPriceGroup { get; set; }
    }
}
