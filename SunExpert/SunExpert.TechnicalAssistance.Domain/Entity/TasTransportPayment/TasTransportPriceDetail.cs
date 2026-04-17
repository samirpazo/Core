namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPriceDetail
    {

        public int TrdID { get; set; } //PK
        public int TrpID { get; set; } //FK
        public int TspID { get; set; } //FK

        public string TrdName { get; set; } //Nombre del parametro
        public decimal TrdValueNumber { get; set; } //Valor de Parametros- Obligatorio
        public byte TypeTransportParam { get; set; }
        public byte TypeValue { get; set; }
        public int TspValue { get; set; }
        public byte TspSort { get; set; }
        public bool TspCalculate { get; set; }
        public bool TspCalculateAditional { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual TasTransportPrice TasTransportPrice { get; set; }

    }
}
