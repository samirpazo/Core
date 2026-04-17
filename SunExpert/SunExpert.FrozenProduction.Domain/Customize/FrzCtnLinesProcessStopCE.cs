using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnLinesProcessStopCE
    {
        public int LpsID { get; set; }
        public int ClpID { get; set; }
        public DateTime? LpsDate { get; set; }
        public byte? TypePlace { get; set; }
        public byte? TypeAction { get; set; }
        public byte? TypeCategory { get; set; }
        /*public string LpsResponsible { get; set; }
        public string LpsReason { get; set; }*/
        public int? CrpID { get; set; }
        public int? RsdID { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public string LpsDetail { get; set; }
        public byte? TypeEquipment { get; set; }
        public byte? TypeAssignment { get; set; }

        public int? LpsPersonIndirect { get; set; }
    }
}
