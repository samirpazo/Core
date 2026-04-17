using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasListSupplieDetailCE
    {
        public int DspID { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public string PlDescription { get; set; }
        public int PlID { get; set; }
        public string CodSenasa { get; set; }
        public string CodPPL { get; set; }
        public int LsDuration { get; set; }
        public string LsDosisHa { get; set; }
        public int UsrCreateID { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public string LsFrequencyAplication { get; set; }
        public string LsLmrPeru { get; set; }
        public string LsLmrUe { get; set; }
        public string LsLmrUsa { get; set; }
        public string LsLmrGb { get; set; }
        public string LsLmrJapan { get; set; }
        public string LsLmrCorea { get; set; }
    }
}
