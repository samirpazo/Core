using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTimeCaliberCE
    {
        public int TicID { get; set; }
        public DateTime? TicTime { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCaliber { get; set; }
        public byte? TypeGroup { get; set; }

        public int UsrCreateID { get; set; }

        public byte SecStatus { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCaliberName { get; set; }
    }
}
