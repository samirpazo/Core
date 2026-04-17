using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzAssemblyBigBox
    {
        [Key]
        public int AbbID { get; set; }
        public int CumID { get; set; }
        public decimal WeightNet { get; set; }
        public decimal WeightAverageBag { get; set; }
        public int NumberOfBags { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<FrzAssemblyBigBoxDetail> FrzAssemblyBigBoxDetails { get; set; }
        public int? TypePacking { get; set; }
        public int PklID { get; set; }
        public int AbbStatus { get; set; }
        public int typeArmed { get; set; }
        public int PliID { get; set; }
        public int TrnID { get; set; }
        public string TraceabilityID { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public byte PklByp { get; set; }
        public int VrtID { get; set; }
        public int CecID { get; set; }
    }
}
