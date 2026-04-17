namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzAcidityFrozenCE
    {
        public int FafID { get; set; } // llave primaria 
        public int FfsID { get; set; } // llave foranea
        public decimal FafAcidityValue { get; set; }
        public int VrtID { get; set; } // variedad
        public string VrtDescription { get; set; }
        public byte FafStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

    }
}
