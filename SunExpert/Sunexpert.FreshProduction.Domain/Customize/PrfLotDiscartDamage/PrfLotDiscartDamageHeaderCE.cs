namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfLotDiscartDamageHeaderCE
    {
        public int LdhID { get; set; }
        public int RcfID { get; set; }
        public decimal LdhMatureDiscart { get; set; }
        public decimal LdhOverweight { get; set; }
        public decimal LdhColor { get; set; }
        public decimal LdhCaliber06 { get; set; }
        public decimal LdhCaliber14 { get; set; }
        public decimal LdhCaliber16 { get; set; }
        public decimal LdhDamage { get; set; }
        public int LdhQuantityShows { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public string LdhObservation { get; set; }
        public int LdhDiscartJaba { get; set; }
        public int LdhSampledJaba { get; set; }
    }
}
