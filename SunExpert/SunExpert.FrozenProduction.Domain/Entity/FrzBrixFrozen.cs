using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzBrixFrozen
    {
        [Key]
        public int FbfID { get; set; } // llave primaria 
        public int FfsID { get; set; } // llave foranea
        public decimal FfsBrixValue { get; set; }
        public int VrtID { get; set; } // variedad
        public byte FfsStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual FrzfrozenSampling FrzfrozenSampling { get; set; }
    }
}
