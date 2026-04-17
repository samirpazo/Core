using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnInProcessCE
    {
        public int TrnID { get; set; }
        public string TrnDescription { get; set; }
        public byte? TypeArea { get; set; }
        public DateTime? TnrDateBegin { get; set; }
    }
}
