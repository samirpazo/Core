namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportCoste
    {
        public int Tcc { get; set; }
        public byte TypeCoste { get; set; } //Tipo de Costo
        public byte TypeCultive { get; set; } // Cultivo
        public byte TypeShip { get; set; }
        public int BslID { get; set; } //Linea de Negocio
        public string CceID { get; set; } //Centro de Costo
        public string CsaAccount { get; set; } //Cuenta Contable
        public byte TypeZonLocation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public string PrjCode { get; set; } // proyecto
    }
}
