using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfTimeCaliber
    {
        public int TicID { get; set; }
        public DateTime? TicTime { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCaliber { get; set; }
        public byte? TypeGroup { get; set; }

        public byte SecStatus { get; set; }

        public int UsrCreateID { get; set; }

    }
}
