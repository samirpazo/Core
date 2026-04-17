namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportGetPriceCE
    {
        public int TcpID { get; set; }
        public string TypeCalculate { get; set; }
        public int? Capacity { get; set; }
        public int? Km { get; set; }
        public int IsOldPrice { get; set; }
        public string Empaca { get; set; }
        public string Code { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAditional { get; set; }
        public string LocaleName { get; set; }
        public string ZoneName { get; set; }
        public string TypeTransportName { get; set; }
        public string TypeVehicleName { get; set; }
        public string TypeCultiveName { get; set; }
        public int? CostRange { get; set; }
    }
}
