using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDollTableVP_ListCE
    {
        //public int DtbID { get; set; }
        //public int? DlpID { get; set; }
        public int? DlpTypeDiscard { get; set; }
        public int? CttID { get; set; }
        //public int? DlpStatusObservation { get; set; }
        public int? LncID { get; set; }
        public int? TrnID { get; set; }
        public decimal? AverageWeightJabaN { get; set; }
        //public string DlpJuliano { get; set; }
        public string LncDescription { get; set; }
        public string UsrCreateName { get; set; }
        public string UsrCutterName { get; set; }
        public string CttName { get; set; }
        public int? DlpQuantity { get; set; }
        public int? UsrCreateID { get; set; }
        //public DateTime? SecCreate { get; set; }
    }
}
