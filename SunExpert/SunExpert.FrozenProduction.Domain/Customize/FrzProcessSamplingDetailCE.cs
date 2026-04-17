using SunExpert.FrozenProduction.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProcessSamplingDetailCE
    {
        public int PsgID { get; set; }
        public int? PcsID { get; set; }
        public int? RcfID { get; set; }
        public int? PchID { get; set; }
        public byte? TypeCultive { get; set; }
        public decimal? PsgTotalWeight { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string RcfDate { get; set; }
        public virtual List<FrzProcessSamplingDefectsCE> FrzProcessSamplingDefects { get; set; }
    }
}
