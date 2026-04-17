namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPriceParametersCE
    {
        public int TrdID { get; set; }
        public int TrpID { get; set; }
        public int TspID { get; set; }
        public int ZonID { get; set; }
        public string ZonName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCoste { get; set; }
        public string TypeCosteName { get; set; }
        public byte TypeTransportParam { get; set; }
        public string TypeTransportParamName { get; set; }
        public byte? TypeValue { get; set; }
        public string TypeValueName { get; set; }
        public string TspName { get; set; }
        public decimal TspValueNumber { get; set; } //Valor de Parametros- Obligatorio
        public int? TspValue { get; set; }
        public bool TspCalculate { get; set; }
        public bool TspCalculateAditional { get; set; }
        public byte TspSort { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

    }
}
