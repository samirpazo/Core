namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducerBankCE
    {
        public int BnkID { get; set; }
        public int PrdID { get; set; }
        public string PrdNumberDocument { get; set; }
        public string PrdCardName { get; set; }
        public string PrdAddres { get; set; }
        public string BnkAccountNumber { get; set; }
        public string BnkCCI { get; set; }
        public byte? TypeCurrency { get; set; }
        public byte? TypeBank { get; set; }
        public string Attach1 { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
