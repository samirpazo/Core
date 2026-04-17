using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfReceptionUnloadGuideCE
    {
        public int RftID { get; set; }
        public int? RcfID { get; set; }
        public string RcfCode { get; set; }
        public string TptEnrollment { get; set; }
        public DateTime? RftDateBegin { get; set; }
        public DateTime? RftDateEnd { get; set; }

        public int? AtaID { get; set; }
        public byte? TypeDoll { get; set; }
    }
}
