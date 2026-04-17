using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasConfigurationPriceGroupDetailCE
    {

        public int CpdID { get; set; }
        public int CpgID { get; set; }
        public int CrtID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public string CrtName { get; set; }


        public virtual TasConfigurationPriceGroupCE TasConfigurationPriceGroup { get; set; }

    }
}
