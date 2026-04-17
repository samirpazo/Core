using System;

namespace SunExpert.Logistics.Domain.Filter
{
    public class LgsReferralGuideFilter
    {
        public byte? TypeAreGuide { get; set; }
        public int? UsrID { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte? TypeGuide { get; set; }
        public int? AreID { get; set; }
        public byte? RegState { get; set; }

        public int? RegID { get; set; }
        public int? Format { get; set; }

        public string RegSerie { get; set; }
        public string RegNumber { get; set; }

        public string RegFileExtencion { get; set; }
    }
}
