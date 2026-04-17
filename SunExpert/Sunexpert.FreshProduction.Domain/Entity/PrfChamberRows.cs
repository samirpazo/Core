namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfChamberRows
    {
        public int ChrID { get; set; }
        public int ChaID { get; set; }
        public string ChrDescription { get; set; }
        //public byte ChrPosition { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
