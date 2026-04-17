using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnLinesProcessCutCE
    {
        public int LpcID { get; set; }
        public int ClpID { get; set; }
        public int CttID { get; set; }
        public int? LpcQuantityJaba { get; set; }
        public DateTime LpcDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string TraceabilityID { get; set; }
        public decimal? SumAverageWeight { get; set; }
        public string DescriptionTraceability { get; set; }
        public int? PklID { get; set; }//ID LINEA EMPAQUE
        public int? DtbID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? VrtID { get; set; }
        public string RcfIDS { get; set; }
        public DateTime? PchDateEnd { get; set; }
    }
}
