namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzAcidityFrozen
    {
        //[Key]
        public int FafID { get; set; } // llave primaria 
        public int FfsID { get; set; } // llave foranea
        public decimal FafAcidityValue { get; set; }
        public int VrtID { get; set; } // variedad
        public byte FafStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual FrzfrozenSampling FrzfrozenSampling { get; set; }
    }
}
