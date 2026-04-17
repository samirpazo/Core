namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPriceRateCE
    {
        public int TrrID { get; set; } //PK
        public int TcpID { get; set; } //FK
        public int? InitialValue { get; set; }
        public int? EndValue { get; set; }
        public string Code { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAditional { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public int LocaleID { get; set; }
        public string Locality { get; set; }
        public string TypeCalculate { get; set; }
        public byte TypeTransport { get; set; }
        public int? TypeVehicle { get; set; }
        public byte? TypeCultive { get; set; }
        public int? DestinyID { get; set; }
    }
}
