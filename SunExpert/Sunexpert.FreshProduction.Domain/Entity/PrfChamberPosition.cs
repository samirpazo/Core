namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfChamberPosition
    {
        public int ChpID { get; set; }
        public int ChaID { get; set; }
        public string ChpDescription { get; set; }
        public byte ChpPosition { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
