using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfSupplyingDetail
    {
        public int SpdID { get; set; } // id de mi tabla detalle 
        public int? SppID { get; set; } // id de mi tabla cabecera 
        public int RcfID { get; set; } // id del lote de recepcion
        public int LppID { get; set; } // id de la tabla de irvin 
        public int LlpID { get; set; }

        public byte SpdStatus { get; set; }
        public byte TypeDestiny { get; set; }
        public byte TypeLineProcess { get; set; }
        public int SpdQuantityJaba { get; set; }

        public TimeSpan? SpdHourInitial { get; set; }
        public TimeSpan? SpdHourFinal { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        //public int UsrUpdateID { get; set; }
        //public DateTime SecCreate { get; set; }
        //public DateTime SecUpdate { get; set; }

        //public virtual PrfSupplying DataSupplying { get; set; }
    }
}
