using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfShippingProductionReportCE
    {
        public int PltID { get; set; }
        public string VrtName { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeBoxe { get; set; }
        public string TypeSticker { get; set; }
        public string RcfID { get; set; }
        public int NumberBoxes { get; set; }
        public string CardName { get; set; }
        public string LotSticker { get; set; }
        public string Observations { get; set; }
        public string TypeDestinyPacking { get; set; }
        public int PltWeek { get; set; }
        public DateTime PrintDate { get; set; }



        //extra 
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte TypeDestiny { get; set; }

    }
}
