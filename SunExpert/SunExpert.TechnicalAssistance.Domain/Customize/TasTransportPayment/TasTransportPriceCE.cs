namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPriceCE
    {

        public int TrpID { get; set; }
        public int ZonID { get; set; }
        public string ZonName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCoste { get; set; }
        public string TypeCosteName { get; set; }
        public int TrpRankInitial { get; set; }
        public int TrpRankFinal { get; set; }
        public string TrpRankFull { get; set; }
        public decimal TrpPrice { get; set; }
        public bool TrpCheckPriceAditional { get; set; }
        public bool TrpCheckRoute { get; set; }
        public string TypeRouteName { get; set; }
        public byte? TypeRoute { get; set; }
        public string TrpOperator { get; set; }
        public int? TrpValueRoute { get; set; }
        public decimal? TrpPriceAditional { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }







        //public virtual List<TasTransportPriceDetailCE> items { get; set; }
        //public int cTransportPriceID { get; set; } //Codigo
        //public string cZonID { get; set; } //Zona ID
        //public string cZonName { get; set; } //Nombre Zona
        //public byte cCultiveID { get; set; } //Cultivo ID
        //public string cCultiveName { get; set; } //Nombre Cultivo
        //public int cVehicleID { get; set; } //Vehiculo ID
        //public string cVehicleName { get; set; } //Nombre Vehiculo
        //public byte cCosteID { get; set; } //Costo ID
        //public string cCosteName { get; set; } //Nombre Costo
        //public byte cTypeTripID { get; set; } //Tipo de viaje ID
        //public string cTypeTripName { get; set; } //Tipo de viaje
        //public byte cKmRouteID { get; set; } //KM ID
        //public string cKmRouteName { get; set; } //KM
        //public double cPrice { get; set; } //Precio
        //public double cPriceAditional { get; set; } //Precio Adicional
        //public int cCapacity { get; set; } //Capacidad
        //public byte cState { get; set; } //Controlador Estados
    }
}
