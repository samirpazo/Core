using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingResponsibleLinesCE
    {


        public int? RldID { get; set; }
        public int? PrlID { get; set; }
        public int? PbpID { get; set; }
        public int? PlpID { get; set; }
        public byte? RldState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual List<FrzPackingResponsibleLinesDetail> FrzPackingResponsibleLinesDetail { get; set; }
        public int? NtpID { get; set; }
        public string PsbDescription { get; set; }
    }
}
