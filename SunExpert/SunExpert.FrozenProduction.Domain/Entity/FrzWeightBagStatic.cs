using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzWeightBagStatic
    {
        [Key]
        public int WbsID { get; set; }
        public int FasID { get; set; }
        public string NameBag { get; set; }

        public decimal WeightBag { get; set; }
        public int UsrID { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public int SecStatus { get; set; }

        public int? UsrUpdateID { get; set; }

        public virtual FrzAssemblyStatic frzAssemblyStatic { get; set; }
    }
}
