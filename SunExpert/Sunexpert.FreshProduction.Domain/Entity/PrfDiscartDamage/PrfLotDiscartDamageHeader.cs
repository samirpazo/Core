using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotDiscartDamageHeader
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

        public decimal LdhDiscartTotal { get; set; }
        public decimal LdhDiscartTotalPerce { get; set; }
        public decimal LdhWeightExportable { get; set; }
        public decimal LdhWeightAverageJaba { get; set; }

        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public virtual List<PrfLotDiscartDamage> itemsDetails { get; set; }
        public string LdhObservation { get; set; }
        public int LdhDiscartJaba { get; set; }
        public int LdhSampledJaba { get; set; }

    }
}
