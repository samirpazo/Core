using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfBrixColorDetailCE
    {
        public int BcdID { get; set; }
        public int BrxID { get; set; }
        public int BxcID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? BcdStatus { get; set; }
        public byte? Secstatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public string BxcColorDescription { get; set; }

        public string BxcColorHexadecimal { get; set; }
    }
}
