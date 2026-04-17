using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfSampleDamageCultive
    {
        public PrfSampleDamageCultive()
        {
            SecUpdate = DateTime.Now;
        }
        public int SdpID { get; set; }
        public byte TypeDamage { get; set; }
        public int PlgID { get; set; }
        public string SdpDescription { get; set; }
        public string SdpAbbreviation { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? SdpStatus { get; set; }




        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
