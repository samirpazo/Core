namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPriceRate
    {
        public int TrrID { get; set; } //PK
        public int TcpID { get; set; } //FK
        public int InitialValue { get; set; }
        public int EndValue { get; set; }
        public string Code { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAditional { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
