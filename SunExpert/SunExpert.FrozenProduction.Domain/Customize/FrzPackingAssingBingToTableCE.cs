using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingAssingBingToTableCE
    {
        public int PabID { get; set; }
        public int PwpID { get; set; }
        public int? AbbID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? SecStatus { get; set; }
        public decimal? weightbingsbegin { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string PwsDescription { get; set; }
        public string CumNombre { get; set; }
        public string jsonPwpID { get; set; }
        public string TraceabilityID { get; set; }
        public int? TypePacking { get; set; }
        public int? PliID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? VrtID { get; set; }
        public int? TrnID { get; set; }
    }
}
