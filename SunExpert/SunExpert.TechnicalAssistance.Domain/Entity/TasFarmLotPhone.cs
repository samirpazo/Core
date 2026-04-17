using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasFarmLotPhone
    {
        public int FlpID { get; set; }
        public int FlpType { get; set; }
        public int FltID { get; set; }
        public string FlpDoc { get; set; }
        public string FlpPhone { get; set; }
        public string FlpName { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

    }
}
