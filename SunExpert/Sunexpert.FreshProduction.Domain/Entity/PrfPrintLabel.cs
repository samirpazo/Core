using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfPrintLabel
    {
        public int PrlID { get; set; } //ID TABLA
        public int SppID { get; set; } //ID ABASTECIMIENTO
        public int TrnID { get; set; } //ID TURNO
        public int WkrID { get; set; } // ID TRABAJADOR, ID CONTRATO
        public byte Quantity { get; set; }
        public byte PrlStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
