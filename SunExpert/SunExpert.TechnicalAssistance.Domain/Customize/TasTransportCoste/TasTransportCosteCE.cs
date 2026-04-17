namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportCosteCE
    {
        public int Tcc { get; set; }
        public byte? TypeCoste { get; set; } //Tipo de Costo
        public string TypeCosteName { get; set; }
        public byte? TypeCultive { get; set; } // Cultivo
        public string TypeCultiveName { get; set; }
        public byte? TypeShip { get; set; }
        public string TypeShipName { get; set; }
        public int? BslID { get; set; } //Linea de Negocio
        public string BslName { get; set; }
        public string CceID { get; set; } //Centro de Costo
        public string CceName { get; set; }
        public string CsaAccount { get; set; } //Cuenta Contable
        public string CsaAccountName { get; set; }
        public string CsaAccountConcept { get; set; }
        public string CsaDescription { get; set; }
        public byte? SecStatus { get; set; }

        public string PrjCode { get; set; } // proyecto
        public string PrjName { get; set; } // Nombre proyecto



        public byte? TypeZonLocation { get; set; }
        public string TypeZonLocationName { get; set; }

    }
}
