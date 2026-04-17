using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzColorFrozen
    {
        [Key]
        public int FcfID { get; set; }
        public int FfsID { get; set; } // llave foranea
        public int CbcID { get; set; }
        public decimal FcfColorValue { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; } // variedad
        public byte FcfStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual FrzfrozenSampling FrzfrozenSampling { get; set; }
    }
}
