using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingWorkStationProcessCE
    {
        public int PwpID { get; set; }
        public int? PwsID { get; set; }
        public int? PggID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreate { get; set; }
        public int? SecStatus { get; set; }
        public int? TrnID { get; set; }
        public int? PwpStatus { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdate { get; set; }
        public string PwsDescription { get; set; }
        public string PggNameGroup { get; set; }
        public int? numberPerson { get; set; }
        public int? AbbID { get; set; }
        public string TraceabilityID { get; set; }
        public int? TypePacking { get; set; }
        public int? PliId { get; set; }
        public FrzPackingLineInPeriodsCE Period { set; get; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int VrtID { get; set; }
    }
}
