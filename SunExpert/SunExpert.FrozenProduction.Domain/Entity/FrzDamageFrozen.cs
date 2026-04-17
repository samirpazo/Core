using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDamageFrozen
    {
        [Key]
        public int FdfID { get; set; }
        public int FfsID { get; set; } // llave foranea 
        public int? DfcID { get; set; }
        public string FdfDamageValue { get; set; }
        public decimal? FdfPercentage { get; set; }
        public decimal FdfAmountFruit { get; set; }
        public int VrtID { get; set; } // variedad
        public byte FdfStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual FrzfrozenSampling FrzfrozenSampling { get; set; }
    }
}
