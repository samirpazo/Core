using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzAssemblyStatic
    {
        [Key]
        public int FasID { get; set; }
        public string FasDescription { get; set; }
        public int NumberBags { get; set; }
        public decimal WeightAverageBags { get; set; }
        public decimal WeightNetBags { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrID { get; set; }
        public byte FasStatus { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? ClpID { get; set; }
        public int? TrnID { get; set; }
        public int? TypeCultive { get; set; }
        public virtual List<FrzWeightBagStatic> DataWeightBags { get; set; }
        //public int? ColorID { get; set; }
        public int? CumID { get; set; }
        public DateTime? FasHour { get; set; }
        public int? FasCarNumber { get; set; }
        public int? CbdID { get; set; }
        public int? TypeCut { get; set; }
        public int? TypeCarConditioned { get; set; }
        public int? VrtID { get; set; }
    }
}
