using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLinesProcessPause
    {
        public int? LpsID { get; set; }
        public int? PliID { get; set; }
        public DateTime? LpsDate { get; set; }
        public int? TypePlace { get; set; }
        //public int TypeAction { get; set; }
        public int? TypeCategory { get; set; }
        public int? CrpID { get; set; }
        public int? RsdID { get; set; }
        public int? LpsPersonIndirect { get; set; }
        /*public int PlgID { get; set; }
        public DateTime LppHourBegin { get; set; }
        public DateTime LppHourEnd { get; set; }*/

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
