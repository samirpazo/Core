namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfChamberColumn
    {
        public int ChcID { get; set; }
        public int ChaID { get; set; }
        public string ChcDescription { get; set; }
        //public byte ChcPosition { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
