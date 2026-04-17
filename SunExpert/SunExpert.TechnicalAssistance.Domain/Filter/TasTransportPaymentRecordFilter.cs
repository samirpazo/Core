using System;

namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class TasTransportPaymentRecordFilter
    {
        public string Search { get; set; }
        public byte? LocalityID { get; set; }
        public int? PymZoneID { get; set; }
        public byte? PymDestinationID { get; set; }
        public string VehID { get; set; }
        public int? PymYear { get; set; }
        public int? PymWeek { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
    }
}
