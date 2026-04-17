using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLinesProcessPauseCE
    {
        public int? LpsID { get; set; }
        public int? PliID { get; set; }
        public DateTime LpsDate { get; set; }
        public int? TypePlace { get; set; }
        public int? TypeAction { get; set; }
        public int? TypeCategory { get; set; }
        public int? CrpID { get; set; }
        public int? RsdID { get; set; }
        public DateTime? LpsDateBegin { get; set; }
        public DateTime? LpsDateEnd { get; set; }
        public int? LpsPersonIndirect { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? PliState { get; set; }
    }
}
