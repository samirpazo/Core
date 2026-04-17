using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotProduction
    {
        [Key]
        public int LprID { get; set; }
        public int? LprAlert { get; set; }
        public int? LprTotalJava { get; set; }
        public decimal? LprGrossWeight { get; set; }
        public decimal? LprNetWeight { get; set; }
        public int? LprStatus { get; set; }
        public int SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        // public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        //public DateTime? SecUpdate { get; set; }
        public string LotCode { get; set; }

        public virtual List<PrfLotProductionDetail> DetailsLotProduction { get; set; }
    }
}
