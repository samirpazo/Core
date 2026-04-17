using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnMeasurementMinuteCE
    {
        public int? CmmID { get; set; }
        public int? ClpID { get; set; }
        public int? CttID { get; set; }
        public int? TrnID { get; set; }
        public byte? TypeCultive { get; set; }
        public int? PdgID { get; set; }
        public int? PgdID { get; set; }
        public int? PrsID { get; set; }
        public byte? TypeRoll { get; set; }
        public int? PchID { get; set; }
        public DateTime? CmmHourInitial { get; set; }
        public DateTime? CmmHourEnd { get; set; }
        public int? CmmNumbersMango { get; set; }


        public string PgdDatosPerson { get; set; }
        public string TypeRollName { get; set; }
        public string CmmHourInitialN { get; set; }
        public string CmmHourEndN { get; set; }
        public string LncDescription { get; set; }
        public string PdgNameGroup { get; set; }
        public string CttName { get; set; }
        public string TnrObservation { get; set; }
        public string DedDescription { get; set; }


        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
