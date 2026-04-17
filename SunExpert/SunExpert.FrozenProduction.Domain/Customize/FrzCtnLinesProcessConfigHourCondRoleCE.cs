using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnLinesProcessConfigHourCondRoleCE
    {
        public int? CrlID { get; set; }
        public byte? TypeCultive { get; set; }
        public string CrlNameRol { get; set; }
        public byte? SecStatus { get; set; }
        public decimal? CrlMinimunTarget { get; set; }
        public byte? TypeUnitMeasurement { get; set; }
        public byte? TypeTimeMeasurement { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? TypeLabour { get; set; }
        public byte? TypeFreezing { get; set; }
        public int? CecID { get; set; }
        public int? PhrID { get; set; }
        public decimal PhrQuantity { get; set; }
        public string PhrObservation { get; set; }
        public int? PchID { get; set; }
        public int? TrnID { get; set; }
    }
}
