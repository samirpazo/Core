using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzAssemblyBigBoxCE
    {
        [Key]
        public int AbbID { get; set; }
        public int CumID { get; set; }
        public decimal? WeightNet { get; set; }
        public decimal? WeightAverageBag { get; set; }
        public int? NumberOfBags { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<FrzAssemblyBigBoxDetail> FrzAssemblyBigBoxDetails { get; set; }
        public string CumNombre { get; set; }
        public int? TypePacking { get; set; }
        public string TypePackingName { get; set; }
        public int? ColorID { get; set; }
        public int? PklID { get; set; }
        public int? AbbStatus { get; set; }
        public string LineName { get; set; }
        public int? typeArmed { get; set; }
        public int? PliID { get; set; }
        public string TypePeriodName { get; set; }
        public string TypeCutName { get; set; }
        public string typeArmedName { get; set; }
        public int? TrnID { get; set; }
        public string TraceabilityID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public byte? PklByp { get; set; }
        public int? VrtID { get; set; }
        public int? isRepacking { get; set; }
        public int? TypeCut { get; set; }
        public int? CecID { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public virtual List<FrzCtnLinesProcessCutCE> TraceabilityIDs { get; set; }
        public int? PchID { get; set; }
        public string TypeCutNameAcondition { get; set; }
    }
}
