using System;

namespace Sunexpert.FreshProduction.Domain.Filter
{
    public class PrfTreatmentFilter
    {
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? TnkID { get; set; }
        public DateTime? TnkHourEntry { get; set; }
        public DateTime? TnkHourExit { get; set; }
        public DateTime? DateEndCooling { get; set; }

        public byte? TypeDestiny { get; set; }
    }
}
