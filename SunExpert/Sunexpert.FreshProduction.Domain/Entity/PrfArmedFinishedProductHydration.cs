namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfArmedFinishedProductHydration
    {
        public int FphID { get; set; }

        public decimal? NumInSale { get; set; }
        public decimal? NumInSaleHidro { get; set; }
        public byte? SecStatus { get; set; }

        public int? UsrCreateID { get; set; }

        public int? UsrUpdateID { get; set; }

    }
}
