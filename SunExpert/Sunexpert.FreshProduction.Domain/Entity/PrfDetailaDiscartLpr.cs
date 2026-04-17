using System.ComponentModel.DataAnnotations;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfDetailaDiscartLpr
    {
        [Key]
        public int DetDisID { get; set; }
        public int? DisLprID { get; set; }
        public int? DetDisName { get; set; }
        public decimal? DetQuantity { get; set; }
        public decimal? DetPercentage { get; set; }
        public int? SecStatus { get; set; }
        public virtual PrfLotProductionDiscart LotProductionDiscart { get; set; }
    }
}
