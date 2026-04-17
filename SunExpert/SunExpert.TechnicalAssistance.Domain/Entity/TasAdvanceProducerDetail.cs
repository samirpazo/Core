namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerDetail
    {
        public int? ApdID { get; set; }
        public int AdpID { get; set; }
        public int? LsID { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Description { get; set; }
        public string ArtCode { get; set; }
        public int UsrCreateID { get; set; }
        public byte? SecStatus { get; set; }

        public virtual TasAdvanceProducer AdvanceProducer { get; set; }
    }
}
