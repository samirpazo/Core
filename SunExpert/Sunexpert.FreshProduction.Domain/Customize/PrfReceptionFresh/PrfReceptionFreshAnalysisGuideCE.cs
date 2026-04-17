using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshAnalysisGuideCE
    {

        public int RcfID { get; set; }
        public string RcfIDFormat { get; set; }
        public string RcsNumberHarvestGuide { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public string PrdCardName { get; set; }
        public string FagName { get; set; }
        public string FagAddress { get; set; }
        public string FltName { get; set; }
        public string FltCodSenasa { get; set; }
        public DateTime TnrDateBegin { get; set; }
        public DateTime TrnDateEnd { get; set; }
        public string ZonName { get; set; }
    }
}
