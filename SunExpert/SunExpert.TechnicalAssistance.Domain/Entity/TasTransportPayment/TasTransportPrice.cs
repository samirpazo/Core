namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPrice
    {

        public int TrpID { get; set; } //PK
        public int ZonID { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCoste { get; set; }

        public int TrpRankInitial { get; set; }
        public int TrpRankFinal { get; set; }
        public decimal TrpPrice { get; set; }

        public bool TrpCheckPriceAditional { get; set; }
        public bool TrpCheckRoute { get; set; }

        public byte? TypeRoute { get; set; }
        public string TrpOperator { get; set; }
        public int? TrpValueRoute { get; set; }

        public decimal? TrpPriceAditional { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        //public virtual List<TasTransportPriceDetail> items { get; set; }

        //public int cCodeID { get; set; }
        //public string cZonID { get; set; } //Codigo de Zona
        //public int cCultiveID { get; set; } //Codigo de Cultivo
        //public int cVehicleID { get; set; } //Codigo de Vehiculo
        //public int cCosteID { get; set; } //Codigo Costo
        //public int cTypeTripID { get; set; } //Tipo de viaje
        //public int cKmRouteID { get; set; } //Codigo Kilometro - Definicion
        //public float cPrice { get; set; } //Precio
        //public float cPriceAditional { get; set; } //Precio Adicional
        //public int cCapacity { get; set; } //Capacidad Vehiculo
        //public int UserCreateID { get; set; } //Usuario 
        //public int cChkZon { get; set; } //Zona es Obligatoria Si, No
    }
}
