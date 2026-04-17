using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnLinesProcessConfigHourCondRole
    {
        public int? PhrID { get; set; }
        public int? PchID { get; set; }
        public int? CrlID { get; set; }
        public decimal PhrQuantity { get; set; }
        public string PhrObservation { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? TrnID { get; set; }
    }
}
